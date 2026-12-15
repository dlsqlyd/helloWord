//
//  DHApplicationProtocol.h
//  UDroidHangSDK
//
//  Created by 罗乙洪 on 2021/6/6.
//  Copyright © 2021 droidHang. All rights reserved.
//

#import <Foundation/Foundation.h>
#import <UIKit/UIKit.h>
NS_ASSUME_NONNULL_BEGIN

@protocol DHApplicationProtocol <NSObject>

@optional


/// 初始化
/// @param module 功能模块
+(instancetype)shareInstanceWithDictionary:(NSDictionary *)module;

-(void)DHApplication:(UIApplication*)application didFinishLaunchingWithOptions:(NSDictionary*)launchOptions;

-(void)DHApplication:(UIApplication *)application didRegisterForRemoteNotificationsWithDeviceToken:(NSData *)deviceToken;

-(void)DHApplication:(UIApplication*)application didReceiveRemoteNotification:(NSDictionary *)userInfo fetchCompletionHandler:(void (^)(UIBackgroundFetchResult))completionHandler;

-(void)DHApplication:(UIApplication*)application didFailToRegisterForRemoteNotificationsWithError:(NSError *)error;

-(void)DHApplicationDidBecomeActive:(UIApplication *)application;

-(void)DHApplication:(UIApplication *)application openURL:(NSURL *)url options:(nonnull NSDictionary<NSString*, id> *)options;

-(void)DHApplication:(UIApplication *)application openURL:(NSURL *)url sourceApplication:(NSString *)sourceApplication annotation:(id)annotation;

-(void)initModuleFunctionWithViewController:(UIViewController *)rootViewController;

-(void)setUnityBridgeDelegate:(id<DHUnityBridgeDelegate>)bridgeDelegate;


/// 不带返回值方法
/// @param moduleName 模块名
/// @param function 方法名
/// @param params 参数
/// @param callbackObj 回调的GameObject名称
/// @param cbFunc 回调的方法名称
-(void)invocationModule:(NSString *)moduleName function:(NSString *)function params:(NSDictionary *_Nullable)params callbackGameObject:(NSString *)callbackObj callbackFunc:(NSString *)cbFunc;

/// 带返回值方法
/// @param moduleName 模块名
/// @param function 方法名
/// @param params 参数
-(id)invocationModule:(NSString *)moduleName function:(NSString *)function params:(NSDictionary *_Nullable)params;

/// 初始化
-(void)initWithParams:(NSString *)params callbackGameObject:(NSString *)callbackGameObject callbackFunc:(NSString *)callbackFunc callbackBlock:(void(^)(BOOL initState))callbackBlock;

/// 设置LoginCenter等Url
-(void)setConfigUrl:(NSString *)params;

/// 创建角色
-(void)createRole:(NSString *)params;

/// 进入游戏
-(void)enterGame:(NSString *)params;

/// 角色升级
-(void)levelUp:(NSString *)params;
@end

NS_ASSUME_NONNULL_END
