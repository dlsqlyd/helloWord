import { _decorator, instantiate, AudioSource, AudioClip, Node, director, Prefab} from 'cc';
import { ResourceManager } from "./ResourceManager"
import { IManager } from '../../../Mono/Core/Manager/IManager';
import { IdGenerater } from '../../../Mono/Core/Object/IdGenerater';
import { ETCancellationToken } from '../../../ThirdParty/ETTask/ETCancellationToken';
import { ObjectPool } from '../../../Mono/Core/ObjectPool';
import { CoroutineLockManager } from '../CoroutineLock/CoroutineLockManager';
import { CacheManager } from '../Player/CacheManager';
import { CacheKeys } from '../Const/CacheKeys';
import { TimerManager } from '../../../Mono/Module/Timer/TimerManager';
import { Log } from '../../../Mono/Module/Log/Log';
import * as string from '../../../Mono/Helper/StringHelper'

class SoundItem {
    public isHttp: boolean = false;
    public id: bigint = 0n;
    public audioSource: AudioSource = null;
    public clip: AudioClip = null;
    public path: string = '';
    public token: ETCancellationToken = null;
    private isLoading: boolean = false;

    static create(path: string, isHttp: boolean, audioSource: AudioSource, token?: ETCancellationToken): SoundItem {
        const item = ObjectPool.instance.fetch(SoundItem);
        item.id = IdGenerater.instance.generateId();
        item.path = path;
        item.isHttp = isHttp;
        item.audioSource = audioSource;
        item.token = token || new ETCancellationToken();
        return item;
    }

    async loadClip(): Promise<void> {
        if (this.clip) return;
        
        const id = this.id;
        this.isLoading = true;
        
        try {
            if (this.isHttp) {
                const clip = await this.getOnlineClip(this.path);
                this.isLoading = false;
                if (this.id != id)
                {
                    clip.destroy();
                    ObjectPool.instance.recycle(this);
                    return;
                }
                if(clip == null) return;
                this.clip = clip;
            } else {
                var clip = await ResourceManager.instance.loadAsync<AudioClip>(AudioClip,this.path);
                this.isLoading = false;
                if (this.id != id)
                {
                    ResourceManager.instance.releaseAsset(clip);
                    ObjectPool.instance.recycle(this);
                    return;
                }
                if(clip == null) return;
                this.clip = clip;
            }

            this.audioSource.clip = this.clip;
        } finally {
            this.isLoading = false;
        }
    }

    private async getOnlineClip(url: string, retryCount: number = 3): Promise<AudioClip> {
        if (!url) return null;
        
        const lockKey = `sound_${url}`;
        // const lock = await CoroutineLockManager.instance.wait(lockKey);
        
        // try {
        //     // 伪代码 - 实际需使用Cocos网络模块
        //     return await HttpManager.Instance.downloadAudio(url, retryCount, this.token);
        // } finally {
        //     lock.release();
        // }
    }


    public dispose(): void {
        if (!this.token) return;
        
        this.token.cancel();
        this.token = null;
        this.id = 0n;
        
        if (this.clip != null)
        {
            if (!this.isHttp)
            {
                ResourceManager.instance.releaseAsset(this.clip);
            }
            else
            {
                this.clip.destroy();
            }

            this.clip = null;
        }
        
        if (this.audioSource) {
            this.audioSource.stop();
            this.audioSource.clip = null;
            SoundManager.instance.releaseAudioSource(this.audioSource);
        }
        this.audioSource = null;
        if (!this.isLoading) {
            ObjectPool.instance.recycle(this);
        }
        this.path = null;
    }
}

const INITSOUNDCOUNT = 3;

export class SoundManager implements IManager {
    private static _instance: SoundManager;

    public static get instance(): SoundManager{
        return SoundManager._instance;
    }

    public static readonly DEFAULTVALUE = 10;

    // ---- 音频资源路径 -------------------------------------------------------
    // 路径相对 `assets/assetsPackage`，由 ResourceManager.getBundleAndAssetName
    // 拆成 bundle `audio_sound` + 资源名（"audio/sound/x" → audio_sound / x）。
    // 文件名改了这里必须同步，否则只在运行时打一条 console.error，
    // playSound 静默返回 0n —— 不会有任何异常提示。
    /** 按钮点击（UIButton 的 playSound 开关打开时自动播） */
    public static readonly SFX_CLICK = "audio/sound/commonclick";
    /** 过关 */
    public static readonly SFX_WIN = "audio/sound/sfx_win";
    /** 失败 */
    public static readonly SFX_FAIL = "audio/sound/sfx_fail";
    /** 背景音乐（循环播放） */
    public static readonly BGM_MAIN = "audio/sound/bgm_main";

    private soundItems = new Map<bigint, SoundItem>();
    private soundsPool: AudioSource[] = [];
    private curMusic: SoundItem = null;
    private soundsRoot: Node = null;

    private soundsClipClone: Prefab;

    /**
     * 初始化完成信号。
     *
     * `init()` 里的 `initAsync()` 是**不 await** 的 —— 它要先异步加载
     * `audio/common/source` 预制体，才有 AudioSource 可用。所以在 init() 之后
     * 立刻 playMusic / playSound，`getAudioSource()` 会走到 `createAudioSource()`、
     * 因为 soundsClipClone 还是 null 而返回 null ⇒ **静默不播**（只返回 0n）。
     * 启动阶段要起播 BGM 的调用方必须先 await 这个 Promise。
     */
    private _ready: Promise<void> = null;
    private _markReady: () => void = null;

    public get Ready(): Promise<void> { return this._ready; }

    private musicVolume: number = 10;
    private soundVolume: number = 10;
    public get MusicVolume(): number { return this.musicVolume; }
    public get SoundVolume(): number { return this.soundVolume; }

    public init(): void {

        SoundManager._instance = this;
        this._ready = new Promise<void>((resolve) => { this._markReady = resolve; });
        this.initAsync();
    }
    private async initAsync()
    {
        try {
            this.soundsRoot = new Node('SoundsRoot');
            director.addPersistRootNode(this.soundsRoot);
            this.soundsClipClone = await ResourceManager.instance.loadAsync<Prefab>(Prefab,"audio/common/source");
            // 初始化音频池
            for (let i = 0; i < INITSOUNDCOUNT; i++) {
                this.soundsPool.push(this.createAudioSource());
            }

            // 加载音量设置
            this.setMusicVolume(CacheManager.instance.getInt(CacheKeys.MusicVolume, 10));
            this.setSoundVolume(CacheManager.instance.getInt(CacheKeys.SoundVolume, 10));
        } finally {
            // 即使加载失败也要放行，否则 await Ready 的调用方会永远挂住
            if (this._markReady) { this._markReady(); this._markReady = null; }
        }
    }

    public destroy(): void {
        SoundManager._instance = null;
        this.stopMusic();
        this.stopAllSound();
        this.soundItems.forEach(item => item.dispose());
        this.soundItems.clear();
        
        this.soundsPool.forEach(source => source.node.destroy());
        this.soundsPool = [];
        
        ResourceManager.instance.releaseAsset(this.soundsClipClone);
        this.soundsClipClone = null;

        SoundManager._instance = null;
        for (const clip of this.oneShots.values()) ResourceManager.instance?.releaseAsset(clip);
        this.oneShots.clear();
        this.loadingCues.clear();
        this.soundsRoot.destroy();
    }

    // region Volume Control
    setSoundVolume(value: number): void {
        if (this.soundVolume === value) return;
        
        this.soundVolume = value;
        CacheManager.instance.setInt(CacheKeys.SoundVolume, value);
        
        this.soundItems.forEach(item => {
            if (item !== this.curMusic && item.audioSource) {
                item.audioSource.volume = value / 10;
            }
        });
    }

    setMusicVolume(value: number): void {
        if (this.musicVolume === value) return;
        
        this.musicVolume = value;
        CacheManager.instance.setInt(CacheKeys.MusicVolume, value);
        
        if (this.curMusic?.audioSource) {
            this.curMusic.audioSource.volume = value / 10;
        }
    }
    // endregion

    // region Music Control
    playMusic(path: string, token?: ETCancellationToken): bigint {
        if (!path) return 0n;
        
        if (this.curMusic != null && this.curMusic.path == path)
        {
            if (!this.curMusic.audioSource.playing) this.curMusic.audioSource.play();
            return this.curMusic.id;
        }
        
        const audioSource = this.getAudioSource();
        if (!audioSource) return 0n;
        
        audioSource.loop = true;
        audioSource.volume = this.musicVolume / 10;
        
        const item = SoundItem.create(path, false, audioSource, token);
        this.soundItems.set(item.id, item);
        
        this.loadAndPlay(item);
        this.curMusic?.dispose();
        this.curMusic = item;
        return item.id;
    }

    pauseMusic(pause: boolean): void {
        if (!this.curMusic?.audioSource) return;
        
        if (pause) {
            this.curMusic.audioSource.pause();
        } else {
            this.curMusic.audioSource.play();
        }
    }

    stopMusic(id: bigint = 0n): void {
        if (!this.curMusic || (id !== 0n && id !== this.curMusic.id)) return;
        
        this.curMusic.dispose();
        this.soundItems.delete(this.curMusic.id);
        this.curMusic = null;
    }
    // endregion

    // Short cues share one loaded clip per path, including simultaneous moves.
    private oneShots = new Map<string, AudioClip>();
    private loadingCues = new Map<string, Promise<AudioClip>>();
    private cueSource: AudioSource;

    preloadCue(path: string): Promise<AudioClip> {
        if (this.oneShots.has(path)) return Promise.resolve(this.oneShots.get(path));
        if (!this.loadingCues.has(path)) {
            const pending = ResourceManager.instance.loadAsync<AudioClip>(AudioClip, path)
                .then(clip => {
                    if (clip && SoundManager.instance === this) this.oneShots.set(path, clip);
                    else if (clip) ResourceManager.instance?.releaseAsset(clip);
                    return clip;
                })
                .catch(error => { console.warn('Cue unavailable', path, error); return null; })
                .finally(() => this.loadingCues.delete(path));
            this.loadingCues.set(path, pending);
        }
        return this.loadingCues.get(path);
    }

    playCue(path: string, gain = 1): void {
        if (!this.soundVolume) return;
        const play = (clip: AudioClip) => {
            if (!clip || SoundManager.instance !== this || this.soundVolume <= 0) return;
            if (!this.cueSource) this.cueSource = this.soundsRoot.addComponent(AudioSource);
            this.cueSource.playOneShot(clip, gain * this.soundVolume / 10);
        };
        const cached = this.oneShots.get(path);
        if (cached) play(cached);
        else {
            const started = Date.now();
            this.preloadCue(path).then(clip => {
                if (Date.now() - started < 180) play(clip);
            });
        }
    }

    // region Sound Effects
    playSound(path: string, token?: ETCancellationToken, loop: boolean = false): bigint {
        if (this.soundVolume <= 0) return 0n;
        if (!path) return 0n;
        
        const audioSource = this.getAudioSource();
        if (!audioSource) return 0n;
        
        audioSource.loop = loop;
        audioSource.volume = this.soundVolume / 10;
        
        const item = SoundItem.create(path, false, audioSource, token);
        this.soundItems.set(item.id, item);
        
        this.loadAndPlay(item);
        return item.id;
    }

    async playSoundAsync(path: string, token?: ETCancellationToken): Promise<void> {
        if (this.soundVolume <= 0) return ;
        if (!path) return;
        
        const audioSource = this.getAudioSource();
        if (!audioSource) return;
        
        audioSource.loop = false;
        audioSource.volume = this.soundVolume / 10;
        
        const item = SoundItem.create(path, false, audioSource, token);
        this.soundItems.set(item.id, item);
        
        await this.loadAndPlay(item);
    }

    playHttpAudio(url: string, loop: boolean = false, token?: ETCancellationToken): bigint {
        if (this.soundVolume <= 0) return 0n;
        if (string.isNullOrEmpty(url)) return;
        
        const audioSource = this.getAudioSource();
        if (!audioSource) return 0n;
        
        audioSource.loop = loop;
        audioSource.volume = this.soundVolume / 10;
        
        const item = SoundItem.create(url, true, audioSource, token);
        this.soundItems.set(item.id, item);
        
        this.loadAndPlay(item);
        return item.id;
    }

    async playHttpAudioAsync(url: string, loop: boolean = false, token?: ETCancellationToken): Promise<void> {
        if (this.soundVolume <= 0) return ;
        if (string.isNullOrEmpty(url)) return;
        
        const audioSource = this.getAudioSource();
        if (!audioSource) return;
        
        audioSource.loop = loop;
        audioSource.volume = this.soundVolume / 10;
        
        const item = SoundItem.create(url, true, audioSource, token);
        this.soundItems.set(item.id, item);
        
        await this.loadAndPlay(item);
    }

    stopSound(id: bigint): void {
        const item = this.soundItems.get(id);
        if (item) {
            item.dispose();
            this.soundItems.delete(id);
        }
    }

    stopAllSound(): void {
        this.soundItems.forEach(item => {
            if (item !== this.curMusic) {
                item.dispose();
            }
        });
        this.soundItems.clear();
        if (this.curMusic) {
            this.soundItems.set(this.curMusic.id, this.curMusic);
        }
    }

    private async loadAndPlay(item: SoundItem): Promise<void> {
        var id = item.id;
        await item.loadClip();
        if (item.clip == null)
        {
            return;
        }
        if (item.token?.isCancellationRequested) 
        {
            item.dispose();
            return;
        }
        
        item.audioSource.play();
        if (item.audioSource.loop) return;
        
        const duration = item.clip.getDuration() * 1000;
        await TimerManager.instance.waitAsync(duration + 100, item.token);
        if (item.id == id)
        {
            //回来可能被其他提前终止了
            item.dispose();
        }
    }

    private createAudioSource(): AudioSource {
        if (this.soundsClipClone == null || this.soundsRoot == null)
        {
            Log.error("this.soundsClipClone == null || soundsRoot == null");
            return null;
        }

        var obj = instantiate(this.soundsClipClone);
        this.soundsRoot.addChild(obj);
        return obj.getComponent<AudioSource>(AudioSource);
    }

    private getAudioSource(): AudioSource {
        return this.soundsPool.pop() || this.createAudioSource();
    }

    public releaseAudioSource(source: AudioSource): void {
        if (!source) return;
        
        source.stop();
        source.clip = null;
        this.soundsPool.push(source);
    }
}
