//
//  UDHManager.h
//  UDroidHangSDK
//
//  Created by 罗乙洪 on 2021/1/26.
//

#import <Foundation/Foundation.h>
#import "DroidHangPreprocessor.h"
#import <UIKit/UIKit.h>
#import <DroidHangCommon/DroidHangCommon.h>


NS_ASSUME_NONNULL_BEGIN

@interface UDHManager : NSObject<DHUnityBridgeDelegate>
{
    //当前加载插件配置
    NSDictionary *dhConfig;
    
    //当前加载成功的插件
    NSMutableDictionary *dhConfigDic;
    
}

@property(nonatomic ,assign)BOOL isOpenSocial;
/* webRotation */
@property (nonatomic, assign)BOOL webRotation;

+(instancetype)sharedInstance;

- (void)DHApplication:(UIApplication*)application didFinishLaunchingWithOptions:(NSDictionary*)launchOptions;

- (void)DHApplicationDidBecomeActive:(UIApplication *)application;

- (void)DHApplication:(UIApplication *)application openURL:(NSURL *)url options:(nonnull NSDictionary<NSString*, id> *)options;

- (void)DHApplication:(UIApplication *)application openURL:(NSURL *)url sourceApplication:(NSString *)sourceApplication annotation:(id)annotation;

//保存Token
- (void)DHApplication:(UIApplication *)application didRegisterForRemoteNotificationsWithDeviceToken:(NSData *)deviceToken;

//收到通知
- (void)DHApplication:(UIApplication*)application didReceiveRemoteNotification:(NSDictionary *)userInfo fetchCompletionHandler:(void (^)(UIBackgroundFetchResult))completionHandler;


//注册推送失败原因
- (void)DHApplication:(UIApplication*)application didFailToRegisterForRemoteNotificationsWithError:(NSError *)error;

- (UIInterfaceOrientationMask)application:(UIApplication *)application supportedInterfaceOrientationsForWindow:(UIWindow *)window;

- (void)DHApplication:(UIApplication *)application continueUserActivity:(NSUserActivity *)userActivity restorationHandler:(void (^)(NSArray<id<UIUserActivityRestoring>> * _Nullable))restorationHandler;

//生命周期进入后台
- (void)DHApplicationDidEnterBackground:(UIApplication*)application;

//生命周期进入前台
- (void)DHApplicationWillEnterForeground:(UIApplication*)application;
/// 有返回值的方法映射
/// @param moduleName 模块名称
/// @param function 方法名
/// @param params 参数
- (NSString *)callFuncWithModule:(NSString *)moduleName function:(NSString *)function params:(NSDictionary *_Nullable)params;

/// 无返回值的方法映射
/// @param moduleName 模块名称
/// @param function 方法名
/// @param params 参数
/// @param callObj 回调执行对象
/// @param cbFunc 回调执行方法
- (void)callFuncWithCallbackWithModule:(NSString *)moduleName function:(NSString *)function params:(NSDictionary *_Nullable)params callbackGameObject:(NSString *)callObj callbackFunc:(NSString *)cbFunc;

/// 获取当前配置参数
- (NSDictionary *)getCurrentConfig;

/// 仅供测试使用
/// 进入游戏
- (void)callFuncEnterGame:(NSDictionary *)params;

/// 仅供测试使用
/// 升级
- (void)callFuncLevelUp:(NSDictionary *)params;

/// 仅供测试使用
/// 角色创建
- (void)callFuncCreateRole:(NSDictionary *)params;

/// 调用初始化
- (void)callFuncInitWithParams:(NSDictionary *)parms;

///
- (void)callFuncSetConfigUrlWithParams:(NSDictionary *)parms;

/// 仅供测试使用
/// 初始化参数更新
- (void)callInitUpateData:(NSDictionary *)parms;

char* callFunc(const char* funcName , const char* params);

void callFuncWithCallback(const char* funcName , const char* params,const char* callbackGameObject ,const char* callbackFunc);
@end

NS_ASSUME_NONNULL_END
