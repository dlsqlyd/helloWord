## UI Framework


## 依赖


##[接入文档](https://dhgames2011.feishu.cn/docs/doccnBv4NcxhwFeeJxNgVx5qZAe#)

## [详细设计](https://dhgames2011.feishu.cn/docs/doccnBv4NcxhwFeeJxNgVx5qZAe#)


## ChangeLog
#### 0.0.1
1. 基础版本

#### 0.0.4
1. 增加依赖

#### 0.0.6
1. 修复Editor编译问题
2. 增加资源加载接口

#### 0.0.7-preview.1
1. AssetsManager增加接口CheckAssetsValid，用于检查资源地址是否有效
2. AssetsManager增加接口CheckAssetsValidStrict，用于检查资源地址是否有效，同时检查资源的AssetBundle是否存在
3. 增加虚拟文件系统，用于提供类似系统File或者Directory功能
4. VirtualFileSystem增加GetFiles用于获取指定地址下所有资源地址
#### 0.0.7-preview.8
1. 延迟处理AssetManager的异步接口的回调
#### 0.0.7-preview.9
1. 修复延迟处理AssetManager的异步接口极限情况下release资源时的bug
#### 0.0.7-preview.10
1. 将处理异步回调的时机由Update移到LateUpdate
#### 0.0.8-preview.1
1. 增加多渠道文件拷贝功能
2. 增加构建整包时自动生成.0和.1热更新资源a
#### 0.0.8-preview.4
1. 修复构建时有文件名相同导致的热更新下载失败问题
#### 0.0.8-preview.5
1. 修复构建时有文件名相同导致的热更新下载失败问题
#### 0.0.8-preview.6
1. 优化GetAssetPath接口
#### 0.0.8-preview.7
1. UseAssetBundle的初始化方式
#### 0.0.8-preview.8
1. lua编译的路径使用相对路径
#### 0.0.8-preview.9
1. 去掉一些不必要的log
#### 0.0.8-preview.10
1. 更新GetAssetPath使用方法
#### 0.0.8-preview.11
1. 编译lua时同时删除旧的bytes文件的meta文件
#### 0.0.8-preview.12
1. 增加Init接口
2. 简化 DHAddressableRuntimeConfig 类名为 DHAssetsConfig
#### 0.0.8-preview.13
1. 优化Init接口
#### 0.0.8-preview.18
1. 优化设置Group组建效率
#### 0.1.0
1. 修复meta改变时设置Group组失败的问题
2. 更新UDownload初始化接口
3. 发布0.1.0正式版本
#### 0.1.1
1. 将SceneManager整理到Assets组件
2. AssetsManager增加泛型加载接口
#### 0.1.2
1. 删除无用的脚本
#### 0.1.3
1. 同步的接口直接返回结果，去掉action回调
#### 0.1.4
1. 修复Editor释放Spriter报错的问题
#### 0.1.5
1. 增加取消异步改为同步加载的接口
1. 修复Editor释放Spriter报错的问题
#### 0.1.6
1. 修复卸载场景时的没有回调
#### 0.1.7
1. 优化《文件夹过滤加载器》支持刷新folder到group
#### 0.1.8
1. 修改报错
#### 0.1.9
1. 【修复】对同一个资源同时多次异步加载并且同时取消变为同步加载时异常释放
2.新加的事件一定要先到pending列表里，等下一帧才加到处理列表里
#### 0.1.10
1. 增加可以编译package下lua脚本的逻辑
#### 0.1.11
1. 修改异步加载sprite获取handleId的问题
#### 0.2.0
1. 增加自定义Catalog生成
2. 增加Addressable自定义构建代码
#### 0.2.1
1. 修改某种情况下lateupdate报错
#### 0.2.2
1. 不主动依赖"com.droidhang.assetgraph": "0.0.2"，需要项目组自己导入
2. 修改延迟处理异步加载结果的方式
#### 0.2.3
1. 去掉多此一举的lock
#### 0.2.4
1. 抛出UnityException异常，避免XLua的堆栈显示不出
2. 对于single模式加载的场景也可以卸载

#### 0.3.0
1. 增加aysnc await语法糖异步调用方式
2. 增加二进制Catalog对WebGL的支持
3. 更新对UniTask Foundation组件依赖版本号

### 0.3.1
1. 修复命名空间问题

### 0.3.2
### 0.3.3
1. 修复WebGL平台对UDownload的依赖

### 0.3.4
1. 修复异步任务异常

### 0.3.5
1. 修复Catalog加载问题
2. 修复DHAssetBundleProvider不支持Web的问题

### 0.3.6
1. 为了WebGL，暂时回退二进制catalog功能；