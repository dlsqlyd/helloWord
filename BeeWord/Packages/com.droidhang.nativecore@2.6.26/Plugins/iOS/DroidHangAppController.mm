//
//  DHAppController.m
//  UDroidHangSDK
//
//  Created by 罗乙洪 on 2021/1/27.
//


#import "DroidHangPreprocessor.h"
#import "impl/UDHManager.h"

#ifdef DH_BUILD_WITH_UNITY

#import "UnityAppController.h"

@interface DroidHangAppController : UnityAppController

@end

IMPL_APP_CONTROLLER_SUBCLASS (DroidHangAppController)

#else

@interface DroidHangAppController : NSObject

@end

#endif

@implementation DroidHangAppController

- (BOOL)application:(UIApplication*)application didFinishLaunchingWithOptions:(NSDictionary*)launchOptions
{
#ifdef DH_BUILD_WITH_UNITY
    [super application:application didFinishLaunchingWithOptions:launchOptions];
#endif
    
    [[UDHManager sharedInstance] DHApplication:application didFinishLaunchingWithOptions: launchOptions];

    return YES;
}

- (void)applicationDidBecomeActive:(UIApplication *)application {
    
#ifdef DH_BUILD_WITH_UNITY
    [super applicationDidBecomeActive:application];
#endif
    
    [[UDHManager sharedInstance] DHApplicationDidBecomeActive:application];
    
}

//保存Token
-(void)application:(UIApplication *)application didRegisterForRemoteNotificationsWithDeviceToken:(NSData *)deviceToken {
    
    [[UDHManager sharedInstance] DHApplication:application didRegisterForRemoteNotificationsWithDeviceToken:deviceToken];
}

//注册推送失败原因
-(void)application:(UIApplication*)application didFailToRegisterForRemoteNotificationsWithError:(NSError *)error{
    [[UDHManager sharedInstance] DHApplication:application didFailToRegisterForRemoteNotificationsWithError:error];
}

//处理远程推送通知
-(void)application:(UIApplication*)application didReceiveRemoteNotification:(NSDictionary *)userInfo fetchCompletionHandler:(void (^)(UIBackgroundFetchResult))completionHandler{
    NSLog(@"Get message by services");
    
    [[UDHManager sharedInstance] DHApplication:application didReceiveRemoteNotification:userInfo fetchCompletionHandler:completionHandler];
}


- (BOOL)application:(UIApplication *)application openURL:(NSURL *)url options:(nonnull NSDictionary<NSString*, id> *)options
{
    
    [[UDHManager sharedInstance] DHApplication:application openURL:url options:options];
    
#ifdef DH_BUILD_WITH_UNITY
    return [super application:application openURL:url options:options];
#else
    return YES;
#endif
}

- (BOOL)application:(UIApplication *)application openURL:(NSURL *)url sourceApplication:(NSString *)sourceApplication annotation:(id)annotation {
    
#ifdef DH_BUILD_WITH_UNITY
    return [super application: application openURL:url sourceApplication:sourceApplication annotation: annotation];
#else
    
    [[UDHManager sharedInstance] DHApplication: application openURL:url sourceApplication:sourceApplication annotation: annotation];
    
    return YES;
#endif
    
}

- (BOOL)application:(UIApplication *)application continueUserActivity:(NSUserActivity *)userActivity restorationHandler:(void (^)(NSArray<id<UIUserActivityRestoring>> * _Nullable))restorationHandler {
    
#ifdef DH_BUILD_WITH_UNITY
    [super application:application continueUserActivity:userActivity restorationHandler:restorationHandler];
#else
    [[UDHManager sharedInstance] DHApplication:application continueUserActivity:userActivity restorationHandler:restorationHandler];
    return YES;
#endif
}

-(UIInterfaceOrientationMask)application:(UIApplication *)application supportedInterfaceOrientationsForWindow:(UIWindow *)window {
    
#if GAME_ORIENTATION_PORTRAIT
    return [super application:application supportedInterfaceOrientationsForWindow:window];
#else
    return [[UDHManager sharedInstance] application:application supportedInterfaceOrientationsForWindow:window];
#endif
    
    
}

- (void)applicationDidEnterBackground:(UIApplication*)application
{
#ifdef DH_BUILD_WITH_UNITY
    [super applicationDidEnterBackground:application];
#endif
    [[UDHManager sharedInstance]DHApplicationDidEnterBackground:application];
}



- (void)applicationWillEnterForeground:(UIApplication*)application {
#ifdef DH_BUILD_WITH_UNITY
    [super applicationWillEnterForeground:application];
#endif
    [[UDHManager sharedInstance] DHApplicationWillEnterForeground:application];
}

@end
