/****************************************************************************
Copyright (c) 2015-2016 Chukong Technologies Inc.
Copyright (c) 2017-2018 Xiamen Yaji Software Co., Ltd.

http://www.cocos2d-x.org

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in
all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
THE SOFTWARE.
****************************************************************************/
package com.cocos.game;

import android.os.Bundle;
import android.content.Intent;
import android.content.res.Configuration;

import com.cocos.service.SDKWrapper;
import com.cocos.lib.CocosActivity;

public class AppActivity extends CocosActivity {

    /** 给静态方法用的当前 Activity（JSB 反射只能调静态方法，拿不到实例） */
    private static AppActivity sInstance;

    public static boolean gmEnabled() {
        AppActivity activity = sInstance;
        if (activity == null) return false;
        int id = activity.getResources().getIdentifier("gm_apk_enabled", "bool", activity.getPackageName());
        return id != 0 && activity.getResources().getBoolean(id);
    }

    /**
     * 唤起 Google Play 的系统评价浮层。由 JS 侧通过 JSB 反射调用：
     *   native.reflection.callStaticMethod("com/cocos/game/AppActivity", "requestInAppReview", "()V")
     *
     * ⚠️ 名字和签名（"()V"）不能改，改了 JS 那边就调不到了；
     *    而且这个方法必须是 public static void、无参 —— 反射按签名精确匹配。
     */
    public static void requestInAppReview() {
        InAppReviewLauncher.launch(sInstance);
    }

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        // DO OTHER INITIALIZATION BELOW
        sInstance = this;
        SDKWrapper.shared().init(this);
        // 注册 AdMob 的 JS 通道（见 AdMobBridge.java）。只注册，不初始化 SDK ——
        // 广告位 id 由 JS 侧 init 时传进来，改 id 不用重新编 Java。
        // Firebase Analytics 实例（打点见 FirebaseBridge.java，JS 侧通过 JSB 反射调用）
        FirebaseBridge.attach(this);
        AdMobBridge.attach(this);

    }

    @Override
    protected void onResume() {
        super.onResume();
        SDKWrapper.shared().onResume();
        // 从后台切回前台 → 有机会展示开屏广告
        AdMobBridge.onResume(this);
    }

    @Override
    protected void onPause() {
        super.onPause();
        AdMobBridge.onPause(this);
        SDKWrapper.shared().onPause();
    }

    @Override
    protected void onDestroy() {
        // 先松掉静态引用（下面那个 isTaskRoot 早退之前必须执行，否则 Activity 重建后
        // requestInAppReview 会拿到一个已经销毁的实例）
        if (sInstance == this) {
            sInstance = null;
        }
        AdMobBridge.detach(this);
        super.onDestroy();
        // Workaround in https://stackoverflow.com/questions/16283079/re-launch-of-activity-on-home-button-but-only-the-first-time/16447508
        if (!isTaskRoot()) {
            return;
        }
        SDKWrapper.shared().onDestroy();
    }

    @Override
    protected void onActivityResult(int requestCode, int resultCode, Intent data) {
        super.onActivityResult(requestCode, resultCode, data);
        SDKWrapper.shared().onActivityResult(requestCode, resultCode, data);
    }

    @Override
    protected void onNewIntent(Intent intent) {
        super.onNewIntent(intent);
        SDKWrapper.shared().onNewIntent(intent);
    }

    @Override
    protected void onRestart() {
        super.onRestart();
        SDKWrapper.shared().onRestart();
    }

    @Override
    protected void onStop() {
        AdMobBridge.onStop(this);
        super.onStop();
        SDKWrapper.shared().onStop();
    }

    @Override
    public void onBackPressed() {
        SDKWrapper.shared().onBackPressed();
        super.onBackPressed();
    }

    @Override
    public void onConfigurationChanged(Configuration newConfig) {
        SDKWrapper.shared().onConfigurationChanged(newConfig);
        super.onConfigurationChanged(newConfig);
    }

    @Override
    protected void onRestoreInstanceState(Bundle savedInstanceState) {
        SDKWrapper.shared().onRestoreInstanceState(savedInstanceState);
        super.onRestoreInstanceState(savedInstanceState);
    }

    @Override
    protected void onSaveInstanceState(Bundle outState) {
        SDKWrapper.shared().onSaveInstanceState(outState);
        super.onSaveInstanceState(outState);
    }

    @Override
    protected void onStart() {
        SDKWrapper.shared().onStart();
        super.onStart();
    }

    @Override
    public void onLowMemory() {
        SDKWrapper.shared().onLowMemory();
        super.onLowMemory();
    }
}
