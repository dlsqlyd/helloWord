//
//  UDHManager.m
//  UDroidHangSDK
//
//  Created by 罗乙洪 on 2021/1/26.
//

#import "UDHManager.h"
#import "DHApplicationProtocol.h"

void callFuncWithCallback(const char* funcName , const char* params,const char* callbackGameObject ,const char* callbackFunc);
void enterGame(const char* roleInfo);
void levelUp(const char* roleInfo);
void createRole(const char* roleInfo);
void init(const char* params,const char* callbackGameObject,const char* callbackFunc);
void setConfigUrl(const char* params);
void updateInitData(const char* params);
#define SuppressPerformSelectorLeakWarning(Stuff) \
do { \
_Pragma("clang diagnostic push") \
_Pragma("clang diagnostic ignored \"-Warc-performSelector-leaks\"") \
Stuff; \
_Pragma("clang diagnostic pop") \
} while (0)

@implementation UDHManager

static UDHManager* instance = nil;
static NSString *callInternalString = @"DHiOSCallInternalModuleString";


+(instancetype)sharedInstance {
    
    if(instance == nil) {
        instance = [[UDHManager alloc] init];
    }
    
    return instance;
}

- (id)init {
    if ( self = [super init] ) {
        dhConfigDic = [NSMutableDictionary dictionary];
        NSString *path = [[NSBundle mainBundle] pathForResource:@"dhu_channel" ofType:@"plist"];
        dhConfig = [[NSDictionary alloc]initWithContentsOfFile:path];
        if (dhConfig == nil) {
            NSLog(@"未加载到plist文件");
        }else{
            [self initconfig:dhConfig];
        }
    }
    return self;
}

-(void)initconfig:(NSDictionary *)config {
    [config enumerateKeysAndObjectsUsingBlock:^(id  _Nonnull key, id  _Nonnull obj, BOOL * _Nonnull stop) {
        NSString *className = [NSString stringWithFormat:@"DH%@ModuleManager",key];
        if ([obj isKindOfClass:[NSDictionary class]]) {
            Class class = NSClassFromString(className);
            if (class) {
                if ([class respondsToSelector:@selector(shareInstanceWithDictionary:)]) {
                    id <DHApplicationProtocol> instanceObj = [class performSelector:@selector(shareInstanceWithDictionary:) withObject:obj];
                    [dhConfigDic setObject:instanceObj forKey:key];
                }else{
                    NSLog(@"undefined shareInstanceWithDictionary: method");
                }
            }
        }else{
            NSLog(@"undefined %@ class",className);
        }
    }];
}

-(void)SendMessageToUnity:(NSString*)gameObject method:(NSString*)method jsonArgs:(NSString*)jsonArgs {
    if ([gameObject isEqualToString:callInternalString] || [method isEqualToString:callInternalString]) {
        return;
    }
#ifdef DH_BUILD_WITH_UNITY
    if ([NSThread isMainThread]) {
        UnitySendMessage(gameObject.UTF8String, method.UTF8String, jsonArgs.UTF8String);
    }else{
        dispatch_async(dispatch_get_main_queue(), ^{
            UnitySendMessage(gameObject.UTF8String, method.UTF8String, jsonArgs.UTF8String);
        });
    }
#else
    Class class = NSClassFromString(@"_TtC8USDK_IOS13DHDataReciver");
    id shareInstance = [class sharedInstance];
    [shareInstance sendMessageToNativeWithGameObj:gameObject method:method jsonArgs:jsonArgs];

#endif
    
}


- (void)callModule:(NSString *)module func:(NSString *)func params:(id)params {
    [self callFuncWithCallbackWithModule:module function:func params:params callbackGameObject:callInternalString callbackFunc:callInternalString];
}

-(void)DHApplication:(UIApplication*)application didFinishLaunchingWithOptions:(NSDictionary*)launchOptions {
    //支付注册，只能在第一位
    UIViewController* rootViewController;
#ifdef DH_BUILD_WITH_UNITY
    rootViewController = UnityGetGLViewController();
#else
    rootViewController = application.keyWindow.rootViewController;
#endif
    
    [dhConfigDic enumerateKeysAndObjectsUsingBlock:^(id  _Nonnull key, id  _Nonnull obj, BOOL * _Nonnull stop) {
        
        //pay
        if ([obj respondsToSelector:@selector(initModuleFunctionWithViewController:)]) {
            [obj performSelector:@selector(initModuleFunctionWithViewController:) withObject:rootViewController];
        }
        //桥接
        if ([obj respondsToSelector:@selector(setUnityBridgeDelegate:)]) {
            [obj performSelector:@selector(setUnityBridgeDelegate:) withObject:self];
        }
        //关闭桥接
        if ([obj respondsToSelector:@selector(setCloseBackDelegate:)]) {
            [obj performSelector:@selector(setCloseBackDelegate:) withObject:self];
        }
        
        //生命周期
        if ([obj respondsToSelector:@selector(DHApplication:didFinishLaunchingWithOptions:)]) {
            [obj DHApplication:application didFinishLaunchingWithOptions:launchOptions];
        }
    }];
    
//    Class class = NSClassFromString(@"DHLogCenter");
//    id instance = [class performSelector:NSSelectorFromString(@"share")];
//    [instance performSelector:NSSelectorFromString(@"checkFPSStatus")];
//    [[DHLogCenter share] checkFPSStatus];
    
}

//保存Token
-(void)DHApplication:(UIApplication *)application didRegisterForRemoteNotificationsWithDeviceToken:(NSData *)deviceToken {
    
    //DH_USE_NOTIFICATION
    [dhConfigDic enumerateKeysAndObjectsUsingBlock:^(id  _Nonnull key, id  _Nonnull obj, BOOL * _Nonnull stop) {
        if ([obj respondsToSelector:@selector(DHApplication:didRegisterForRemoteNotificationsWithDeviceToken:)]) {
            [obj DHApplication:application didRegisterForRemoteNotificationsWithDeviceToken:deviceToken];
        }
    }];
    
}

//收到通知
-(void)DHApplication:(UIApplication*)application didReceiveRemoteNotification:(NSDictionary *)userInfo fetchCompletionHandler:(void (^)(UIBackgroundFetchResult))completionHandler{
    
    //DH_USE_Appsflyer DH_USE_NOTIFICATION
    [dhConfigDic enumerateKeysAndObjectsUsingBlock:^(id  _Nonnull key, id  _Nonnull obj, BOOL * _Nonnull stop) {
        if ([obj respondsToSelector:@selector(DHApplication:didRegisterForRemoteNotificationsWithDeviceToken:)]) {
            [obj DHApplication:application didReceiveRemoteNotification:userInfo fetchCompletionHandler:completionHandler];
        }
    }];
}

//注册推送失败原因
-(void)DHApplication:(UIApplication*)application didFailToRegisterForRemoteNotificationsWithError:(NSError *)error{
    
    //DH_USE_NOTIFICATION
    [dhConfigDic enumerateKeysAndObjectsUsingBlock:^(id  _Nonnull key, id  _Nonnull obj, BOOL * _Nonnull stop) {
        if ([obj respondsToSelector:@selector(DHApplication:didFailToRegisterForRemoteNotificationsWithError:)]) {
            [obj DHApplication:application didFailToRegisterForRemoteNotificationsWithError:error];
        }
    }];
}

-(void)DHApplicationDidBecomeActive:(UIApplication *)application {
    
    //DH_USE_Appsflyer DH_USE_NOTIFICATION
    [dhConfigDic enumerateKeysAndObjectsUsingBlock:^(id  _Nonnull key, id  _Nonnull obj, BOOL * _Nonnull stop) {
        if ([obj respondsToSelector:@selector(DHApplicationDidBecomeActive:)]) {
            [obj DHApplicationDidBecomeActive:application];
        }
    }];
    
    
    
}

-(void)DHApplication:(UIApplication *)application openURL:(NSURL *)url options:(nonnull NSDictionary<NSString*, id> *)options {
    
    //DH_USE_FB_LOGIN   DH_USE_Appsflyer
    [dhConfigDic enumerateKeysAndObjectsUsingBlock:^(id  _Nonnull key, id  _Nonnull obj, BOOL * _Nonnull stop) {
        if ([obj respondsToSelector:@selector(DHApplication:openURL:options:)]) {
            [obj DHApplication:application openURL:url options:options];
        }
    }];
}

-(void) DHApplication:(UIApplication *)application openURL:(NSURL *)url sourceApplication:(NSString *)sourceApplication annotation:(id)annotation {
    
    //DH_USE_Appsflyer
    [dhConfigDic enumerateKeysAndObjectsUsingBlock:^(id  _Nonnull key, id  _Nonnull obj, BOOL * _Nonnull stop) {
        if ([obj respondsToSelector:@selector(DHApplication:openURL:sourceApplication:annotation:)]) {
            [obj DHApplication:application openURL:url sourceApplication:sourceApplication annotation:annotation];
        }
    }];
    
}

-(void)DHApplication:(UIApplication *)application continueUserActivity:(NSUserActivity *)userActivity restorationHandler:(void (^)(NSArray<id<UIUserActivityRestoring>> * _Nullable))restorationHandler {
    
    //DH_USE_Appsflyer
    [dhConfigDic enumerateKeysAndObjectsUsingBlock:^(id  _Nonnull key, id  _Nonnull obj, BOOL * _Nonnull stop) {
        if ([obj respondsToSelector:@selector(DHApplication:continueUserActivity:restorationHandler:)]) {
            [obj DHApplication:application continueUserActivity:userActivity restorationHandler:restorationHandler];
        }
    }];
    
}

//生命周期进入后台
- (void)DHApplicationDidEnterBackground:(UIApplication*)application {
    [dhConfigDic enumerateKeysAndObjectsUsingBlock:^(id  _Nonnull key, id  _Nonnull obj, BOOL * _Nonnull stop) {
        if ([obj respondsToSelector:@selector(DHApplicationDidEnterBackground:)]) {
            [obj DHApplicationDidEnterBackground:application];
        }
    }];
}

//生命周期进入前台
- (void)DHApplicationWillEnterForeground:(UIApplication*)application {
    [dhConfigDic enumerateKeysAndObjectsUsingBlock:^(id  _Nonnull key, id  _Nonnull obj, BOOL * _Nonnull stop) {
        if ([obj respondsToSelector:@selector(DHApplicationWillEnterForeground:)]) {
            [obj DHApplicationWillEnterForeground:application];
        }
    }];
}

-(void) SocialClose {
    self.isOpenSocial = NO;
}


- (void)AicsClose {
    self.isOpenSocial = NO;
}


-(UIInterfaceOrientationMask)application:(UIApplication *)application supportedInterfaceOrientationsForWindow:(UIWindow *)window {
    
    if (self.isOpenSocial) {
        return UIInterfaceOrientationMaskPortrait;
    }else {
        return UIInterfaceOrientationMaskAllButUpsideDown;
    }
}

//------------------------------ATT相关功能------------------------------
-(void)requestTrackingAuthorizationWithResult {
    
    [[DeviceUtility sharedInstance] requestTrackingAuthorizationWithResult:^(int status) {
        
        [[UDHManager sharedInstance] requestTrackingAuthorizationWithResultComplete:status];
        
    }];
    
}

-(void)requestTrackingAuthorizationWithResultComplete:(int)status {
    
    NSMutableDictionary* pluginArgs = [[NSMutableDictionary alloc]init];
    [pluginArgs setValue:[NSNumber numberWithInt:status] forKey:@"msg"];
    NSString* pluginArgsJson = [DroidHangUtility toJson:pluginArgs];
    
    DHResponseArgsJson *json = [DHResponseArgsJson new];
    json.statusCode = [NSNumber numberWithInt:0];
    json.data = pluginArgsJson;
    
    NSString* methodName = @"OnNativeRequestIOSAttCompleteCallback";
    DHResponseParams *params = [DHResponseParams new];
    params.method = methodName;
    params.argsJson = [json toJson];
    
    [self SendMessageToUnity:DHCallGameObject method:DHCallbackFunction jsonArgs:[params toJson]];
}


-(NSString *)callFuncWithModule:(NSString *)moduleName function:(NSString *)function params:(NSDictionary *_Nullable)params {
    
    NSString *result = @"";
    id instanceObj = dhConfigDic[moduleName];
    if ([instanceObj respondsToSelector:@selector(invocationModule:function:params:)]) {
        result = [instanceObj invocationModule:moduleName function:function params:params];
    }
    return result;
}

-(void)callFuncWithCallbackWithModule:(NSString *)moduleName function:(NSString *)function params:(NSDictionary *_Nullable)params callbackGameObject:(NSString *)callObj callbackFunc:(NSString *)cbFunc{
    
    id instanceObj = dhConfigDic[moduleName];
    if ([instanceObj respondsToSelector:@selector(invocationModule:function:params:callbackGameObject:callbackFunc:)]) {
        [instanceObj invocationModule:moduleName function:function params:params callbackGameObject:callObj callbackFunc:cbFunc];
    }else{
        NSLog(@"unload %@module or unload %@class",moduleName,function);
    }
}

-(NSDictionary *)getCurrentConfig {
    return [dhConfigDic copy];
}

/// 仅供测试使用
/// 进入游戏
-(void)callFuncEnterGame:(NSDictionary *)params {
    
    NSString * stringParams = [DroidHangUtility toJson:params];
    
    enterGame([stringParams UTF8String]);
    
}

/// 仅供测试使用
/// 升级
-(void)callFuncLevelUp:(NSDictionary *)params {
    
    NSString * stringParams = [DroidHangUtility toJson:params];
    
    levelUp([stringParams UTF8String]);
    
}

/// 仅供测试使用
/// 调用初始化
-(void)callFuncInitWithParams:(NSDictionary *)parms {
    
    NSString * stringParams = [DroidHangUtility toJson:parms];
    
    init([stringParams UTF8String], [DHCallGameObject UTF8String], [DHCallbackFunction UTF8String]);
}

/// 仅供测试使用
/// 角色创建
-(void)callFuncCreateRole:(NSDictionary *)params {
    
    NSString * stringParams = [DroidHangUtility toJson:params];
    
    createRole([stringParams UTF8String]);
    
}

- (void)callFuncSetConfigUrlWithParams:(NSDictionary *)parms {
    
    NSString * stringParams = [DroidHangUtility toJson:parms];
    
    setConfigUrl([stringParams UTF8String]);
    
}

- (void)callInitUpateData:(NSDictionary *)parms {
    
    NSString * stringParams = [DroidHangUtility toJson:parms];
    
    updateInitData([stringParams UTF8String]);
}
@end


char* DH_MakeStringCopy (NSString* string)
{
    if (NULL == string) {
        return NULL;
    }
    char* res = (char*)malloc([string lengthOfBytesUsingEncoding:NSUTF8StringEncoding] + 1);
    strcpy(res, [string UTF8String]);
    return res;
}



#if defined(__cplusplus)
extern "C" {
#endif
    
    /// 带返回值的桥接方法
    /// @param funcName 包含模块名字和方法名字
    /// @param params 带入参数
    char* callFunc(const char* funcName , const char* params) {
        NSString *json = [NSString stringWithCString:funcName encoding:NSUTF8StringEncoding];
        NSString *dicString = [NSString stringWithCString:params encoding:NSUTF8StringEncoding];
        NSDictionary *dic = [DroidHangUtility fromJson:dicString];
        
        NSString *moduleName = [json componentsSeparatedByString:@"_"].firstObject;
        
        if ([moduleName isEqualToString:@"Utils"]) {
            moduleName = @"Device";
        }
        
        NSString *methodName = [json componentsSeparatedByString:@"_"].lastObject;
        
        NSString *callFuncString = @"";
        if (moduleName != nil && moduleName.length > 0 && methodName != nil && methodName.length > 0) {
            callFuncString = [[UDHManager sharedInstance]callFuncWithModule:moduleName function:methodName params:dic];
        }
        
        if (![methodName isEqualToString:@"checkPendingTransactionsCount"]) {
            NSString *logString = [DroidHangUtility toJson:@{@"returnString":callFuncString?:@"",
                                                             @"data":dicString}];
            [[DHLogHelper sharedInstance] flexibleSendTag:DH_CStringToNSString(__FILE_NAME__) funcName:DH_CStringToNSString(funcName) data:logString];
        }
        
        
        return DH_MakeStringCopy(callFuncString);
    }
    
    /// 不带返回值的桥接方法
    /// @param funcName 包含模块名字和方法名字
    /// @param params 带入参数
    /// @param callbackGameObject 回调的GameObject名称
    /// @param callbackFunc 回调的方法名称
    void callFuncWithCallback(const char* funcName , const char* params,const char* callbackGameObject ,const char* callbackFunc) {
        NSString *json = [NSString stringWithCString:funcName encoding:NSUTF8StringEncoding];
        NSString *dicString = [NSString stringWithCString:params encoding:NSUTF8StringEncoding];
        NSDictionary *dic = [DroidHangUtility fromJson:dicString];
        NSString *callbackObj = [NSString stringWithCString:callbackGameObject encoding:NSUTF8StringEncoding];
        NSString *cbFunc = [NSString stringWithCString:callbackFunc encoding:NSUTF8StringEncoding];
        
        NSString *moduleName = [json componentsSeparatedByString:@"_"].firstObject;
        NSString *methodName = [json componentsSeparatedByString:@"_"].lastObject;
        if ([moduleName isEqualToString:@"Utils"]) {
            moduleName = @"Device";
        }
        
        [[DHLogHelper sharedInstance] flexibleSendTag:DH_CStringToNSString(__FILE_NAME__) funcName:DH_CStringToNSString(funcName) data:dicString];
        
        if (moduleName != nil && moduleName.length > 0 && methodName != nil && methodName.length > 0) {
            [[UDHManager sharedInstance]callFuncWithCallbackWithModule:moduleName function:methodName params:dic callbackGameObject:callbackObj callbackFunc:cbFunc];
        }
    }
    
    /// 模块初始化
    /// @param params 参数
    /// @param callbackGameObject 回调
    /// @param callbackFunc 回调函数
    void init(const char* params,const char* callbackGameObject,const char* callbackFunc){
        
        [[DeviceUtility sharedInstance]updateInitParamsInfo:[DroidHangUtility fromJson:[NSString stringWithCString:params encoding:NSUTF8StringEncoding]]];
        
        NSDictionary * currentConfig =  [[UDHManager sharedInstance] getCurrentConfig];
        
        /// 初始化状态字典
        NSMutableDictionary *initDictionary = [NSMutableDictionary dictionary];
        [currentConfig enumerateKeysAndObjectsUsingBlock:^(id  _Nonnull key, id  _Nonnull obj, BOOL * _Nonnull stop) {
            [initDictionary setValue:[NSNumber numberWithInt:-1] forKey:key];
        }];
        [currentConfig enumerateKeysAndObjectsUsingBlock:^(id  _Nonnull key, id  _Nonnull obj, BOOL * _Nonnull stop) {
            if ([obj respondsToSelector:@selector(initWithParams:callbackGameObject:callbackFunc:callbackBlock:)]) {
                [obj initWithParams:[NSString stringWithCString:params encoding:NSUTF8StringEncoding] callbackGameObject:[NSString stringWithCString:callbackGameObject encoding:NSUTF8StringEncoding] callbackFunc:[NSString stringWithCString:callbackFunc encoding:NSUTF8StringEncoding] callbackBlock:^(BOOL initState) {
                    /// 初始化成功
                    if (initState == YES) {
                        [initDictionary setValue:[NSNumber numberWithInt:1] forKey:key];
                    }
                    /// 初始化失败
                    else{
                        [initDictionary setValue:[NSNumber numberWithInt:0] forKey:key];
                    }
                }];
            }
        }];
        
        NSArray *initStateArray = initDictionary.allValues;
        BOOL sendUnityMessageState = YES;
        for (NSNumber *initState in initStateArray) {
            if (initState.intValue == -1){
                sendUnityMessageState = NO;
                break;
            }else if (initState.intValue == 0){
                sendUnityMessageState = NO;
                break;
            }
        }
        
        if (sendUnityMessageState) {
            NSDictionary *unityJson = @{@"method":[NSString stringWithCString:callbackFunc encoding:NSUTF8StringEncoding],@"argsJson":@{@"statusCode":[NSNumber numberWithInt:0],@"message":@"initSuccess",@"data":@""}};
            
            [[UDHManager sharedInstance]SendMessageToUnity:[NSString stringWithCString:callbackGameObject encoding:NSUTF8StringEncoding] method:DHCallbackFunction jsonArgs:[DroidHangUtility toJson:unityJson]];
        }else{
            NSDictionary *unityJson = @{@"method":[NSString stringWithCString:callbackFunc encoding:NSUTF8StringEncoding],@"argsJson":@{@"statusCode":[NSNumber numberWithInt:-1],@"message":@"initFail",@"data":@""}};
            [[UDHManager sharedInstance]SendMessageToUnity:[NSString stringWithCString:callbackGameObject encoding:NSUTF8StringEncoding] method:DHCallbackFunction jsonArgs:[DroidHangUtility toJson:unityJson]];
        }
        
        
        if ([[NSBundle mainBundle].infoDictionary[@"ATTRequestAuto"] boolValue]) {
            [[DeviceUtility sharedInstance] requestTrackingAuthorizationWithResult:^(int status) {
                [[UDHManager sharedInstance] requestTrackingAuthorizationWithResultComplete:status];
            }];
        }
        callFuncWithCallback("Device_initSMSDK", "", "","");
    }
    

    /// 设置当前Url map
    /// @param params 参数
    void setConfigUrl(const char* params){
        
        //1.获取当前配置字典
        NSDictionary * currentConfig =  [[UDHManager sharedInstance] getCurrentConfig];
        
        //2.整合当前Url map
        [[DeviceUtility sharedInstance] updateCurrentLoginCenterInfo:[DroidHangUtility fromJson:[NSString stringWithCString:params encoding:NSUTF8StringEncoding]]];
        
        //3.获取整合后的字典
        NSMutableDictionary *currentLoginCenterInfo = [[DeviceUtility sharedInstance] getCurrentLoginCenterDic];
        
        [currentConfig enumerateKeysAndObjectsUsingBlock:^(id  _Nonnull key, id  _Nonnull obj, BOOL * _Nonnull stop) {
            if ([obj respondsToSelector:@selector(setConfigUrl:)]) {
                [obj setConfigUrl:[DroidHangUtility toJson:currentLoginCenterInfo]];
            }
        }];
        
    }
    
    
    /// 角色创建
    /// @param roleInfo 角色信息
    void createRole(const char* roleInfo) {
        
        //1.获取当前配置字典
        NSDictionary * currentConfig =  [[UDHManager sharedInstance] getCurrentConfig];
        
        //2.整合当前Url map
        [[DeviceUtility sharedInstance] updateCurrentRoleInfo:[DroidHangUtility fromJson:[NSString stringWithCString:roleInfo encoding:NSUTF8StringEncoding]]];
        
        //3.获取整合后的字典
        NSMutableDictionary *currentRoleInfo = [[DeviceUtility sharedInstance] getCurrentRoleInfoDic];
        
        [currentConfig enumerateKeysAndObjectsUsingBlock:^(id  _Nonnull key, id  _Nonnull obj, BOOL * _Nonnull stop) {
            if ([obj respondsToSelector:@selector(createRole:)]) {
                [obj createRole:[DroidHangUtility toJson:currentRoleInfo]];
            }
        }];
    }
    
    
    /// 进入游戏
    /// @param roleInfo 角色信息
    void enterGame(const char* roleInfo) {
        //1.获取当前配置字典
        NSDictionary * currentConfig =  [[UDHManager sharedInstance] getCurrentConfig];
        
        //2.整合当前Url map
        [[DeviceUtility sharedInstance] updateCurrentRoleInfo:[DroidHangUtility fromJson:[NSString stringWithCString:roleInfo encoding:NSUTF8StringEncoding]]];
        
        //3.获取整合后的字典
        NSMutableDictionary *currentRoleInfo = [[DeviceUtility sharedInstance] getCurrentRoleInfoDic];
        
        [currentConfig enumerateKeysAndObjectsUsingBlock:^(id  _Nonnull key, id  _Nonnull obj, BOOL * _Nonnull stop) {
            if ([obj respondsToSelector:@selector(enterGame:)]) {
                [obj enterGame:[DroidHangUtility toJson:currentRoleInfo]];
            }
        }];
    }
    
    /// 角色升级
    /// @param roleInfo 角色信息
    void levelUp(const char* roleInfo) {
        //1.获取当前配置字典
        NSDictionary * currentConfig =  [[UDHManager sharedInstance] getCurrentConfig];
        
        //2.整合当前Url map
        [[DeviceUtility sharedInstance] updateCurrentRoleInfo:[DroidHangUtility fromJson:[NSString stringWithCString:roleInfo encoding:NSUTF8StringEncoding]]];
        
        //3.获取整合后的字典
        NSMutableDictionary *currentRoleInfo = [[DeviceUtility sharedInstance] getCurrentRoleInfoDic];
        
        [currentConfig enumerateKeysAndObjectsUsingBlock:^(id  _Nonnull key, id  _Nonnull obj, BOOL * _Nonnull stop) {
            if ([obj respondsToSelector:@selector(levelUp:)]) {
                [obj levelUp:[DroidHangUtility toJson:currentRoleInfo]];
            }
        }];
    }
    
    /// 更新初始化参数
    /// @param params 参数字符
    void updateInitData(const char* params) {
        
        //1.获取当前配置字典
        NSDictionary * currentConfig =  [[UDHManager sharedInstance] getCurrentConfig];
        
        //2.整合当前init map
        [[DeviceUtility sharedInstance]updateInitDataInfo:[DroidHangUtility fromJson:[NSString stringWithCString:params encoding:NSUTF8StringEncoding]]];
        
        //3.获取整合后的字典
        NSMutableDictionary *currentRoleInfo = [[DeviceUtility sharedInstance] getInitParamsDic];

        [currentConfig enumerateKeysAndObjectsUsingBlock:^(id  _Nonnull key, id  _Nonnull obj, BOOL * _Nonnull stop) {
            if ([obj respondsToSelector:@selector(updateInitDataInfo:)]) {
                [obj updateInitDataInfo:[currentRoleInfo copy]];
            }
        }];
    }
    
    //-----------------------------获取设备信息---------------------------------
    const char* getIOSLocaleCountry()
    {
        return DH_MakeStringCopy([DeviceUtility getLocaleCountry]);
    }
    
    const char* getIOSLocaleLang()
    {
        return DH_MakeStringCopy([DeviceUtility getLocaleLang]);
    }
    
    long getStorageAvaiableSpaceIOS()
    {
        NSNumber* space = [DeviceUtility getStorageAvaiableSpace];
        return space.floatValue;
    }
    
    long getStorageTotalSpaceIOS()
    {
        NSNumber* space = [DeviceUtility getStorageTotalSpace];
        return space.floatValue;
    }
    
    const char* getIDFAIOS()
    {
        return DH_MakeStringCopy([DeviceUtility getIDFA]);
    }
    
    const char* getIDFVIOS()
    {
        return DH_MakeStringCopy([DeviceUtility getIDFV]);
    }
    
    const char* getUUIDIOS()
    {
        return DH_MakeStringCopy([DeviceUtility getUUID]);
    }
    
    const char* getAppsFlyerUIDIOS()
    {
        return DH_MakeStringCopy([DeviceUtility getAppsFlyerUID]);
    }
    
    const char* getSMServerIdIOS()
    {
        return DH_MakeStringCopy([DeviceUtility getSMDeviceID]);
    }
    
    int getApplicationOpenFlag()
    {
        return [DeviceUtility GetApplicationStartFlag];
    }
    
    void copyText2ClipboardIOS(const char* input)
    {
        NSString *text = [NSString stringWithUTF8String: input] ;
        [DeviceUtility copyText2Clipboard:text];
    }
    
    const char* getTextFromClipboardIOS()
    {
        NSString *text = [DeviceUtility getTextfromClipboard] ;
        return DH_MakeStringCopy(text);
    }
    
    const char* getDeviceToken()
    {
        return DH_MakeStringCopy([DeviceUtility GetDeviceToken]);
    }
    
    
    //------------------------------ATT相关功能------------------------------
    void nativeRequestTrackingAuthorizationWithResult() {
        
        [[UDHManager sharedInstance] requestTrackingAuthorizationWithResult];
        
    }
    
    static UIAlertController* alertView;
    
    // 跳转到应用自己的设置界面，注意ios版本 >= 10
    void OpenAppSettings()
    {
        if (@available(iOS 14, *)) {
            NSURL *url = [NSURL URLWithString:UIApplicationOpenSettingsURLString];
            if( [[UIApplication sharedApplication]canOpenURL:url] ) {
                [[UIApplication sharedApplication]openURL:url options:@{} completionHandler:nil];
            }
        }
    }
    
    void nativeShowAlertSetting(const char* title, const char* content, const char* okText, const char* cancelText)
    {
        if (alertView == nil) {
            alertView = [UIAlertController alertControllerWithTitle:[[NSString alloc] initWithUTF8String:title] message:[[NSString alloc] initWithUTF8String:content] preferredStyle:UIAlertControllerStyleAlert];
            //为alert增加一个Action，
            UIAlertAction *okActin=[UIAlertAction actionWithTitle:[[NSString alloc] initWithUTF8String:okText] style:UIAlertActionStyleDefault handler:^(UIAlertAction * _Nonnull action){
                OpenAppSettings();
            }];
            [alertView addAction:okActin];
            //为alert增加一个‘取消’按钮
            UIAlertAction *cancelAction=[UIAlertAction actionWithTitle:[[NSString alloc] initWithUTF8String:cancelText] style:UIAlertActionStyleCancel handler:^(UIAlertAction * _Nonnull action){
            }];
            [alertView addAction:cancelAction];
        }
        
#if DH_BUILD_WITH_UNITY
        //显示
        [UnityGetGLViewController() presentViewController:alertView animated:YES completion:nil];
#endif
    }
    
    void nativeMainThrowable(){
        
        [[UDHManager sharedInstance]performSelector:@selector(testMethod)];
        
    }
    
#if defined(__cplusplus)
}
#endif
