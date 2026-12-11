package com.cocos.game;

import android.app.Activity;
import android.util.Log;

import com.google.android.play.core.review.ReviewInfo;
import com.google.android.play.core.review.ReviewManager;
import com.google.android.play.core.review.ReviewManagerFactory;
// play-review 2.x 起，Task/OnCompleteListener 已从 play-core 挪到 GMS。
// 写老路径（com.google.android.play.core.tasks.*）会直接「程序包不存在」编不过。
import com.google.android.gms.tasks.OnCompleteListener;
import com.google.android.gms.tasks.Task;

/**
 * Google Play 应用内评价（In-App Review）的桥接。
 *
 * 用法：`AppActivity.requestInAppReview()`（由 JSB 反射调用，见 RatePopup.ts）。
 *
 * 几个必须知道的限制，否则会误判成"没接上"：
 *   1) 只有 **从 Google Play 安装的正式包** 才真的会弹。侧载安装 / debug 直装 /
 *      没装 Play 商店的设备，`requestReviewFlow()` 会直接失败，而且**不会报错给用户**；
 *   2) 有配额：同一用户短期内调多次，流程可能直接不显示。所以不能把它当
 *      "点了一定弹窗"的按钮来设计；
 *   3) 流程本身在 Play 商店进程里跑，结束后**没有回调告诉应用用户评了几分**
 *      （这是故意的，防止开发者按评分做手脚）。
 *
 * 所以这里的策略是：失败就安静地记一条日志，不弹任何提示，也不做降级跳转 ——
 * 用户体验上等价于"点了之后什么都没发生"。
 */
public class InAppReviewLauncher {

    private static final String TAG = "InAppReview";

    public static void launch(final Activity activity) {
        if (activity == null) {
            Log.w(TAG, "activity is null, skip");
            return;
        }

        // JSB 反射是在引擎的 GL 线程上调进来的，Play Core 必须在主线程用
        activity.runOnUiThread(new Runnable() {
            @Override
            public void run() {
                try {
                    final ReviewManager manager = ReviewManagerFactory.create(activity);

                    Task<ReviewInfo> request = manager.requestReviewFlow();
                    request.addOnCompleteListener(new OnCompleteListener<ReviewInfo>() {
                        @Override
                        public void onComplete(Task<ReviewInfo> task) {
                            if (!task.isSuccessful()) {
                                Log.w(TAG, "requestReviewFlow failed: " + task.getException());
                                return;
                            }

                            ReviewInfo reviewInfo = task.getResult();
                            Task<Void> flow = manager.launchReviewFlow(activity, reviewInfo);
                            flow.addOnCompleteListener(new OnCompleteListener<Void>() {
                                @Override
                                public void onComplete(Task<Void> t) {
                                    // 成功也只是"流程走完了"，拿不到评分，也不需要做什么
                                    Log.i(TAG, "launchReviewFlow completed, success=" + t.isSuccessful());
                                }
                            });
                        }
                    });
                } catch (Throwable t) {
                    // 设备上没有 Play 商店、类找不到…… 一律吞掉，别让游戏崩
                    Log.w(TAG, "in-app review unavailable: " + t);
                }
            }
        });
    }
}
