## NativeCore
NativeCore是一个统一的Android/IOS原生接入库。用以统一登录、支付等涉及Android/IOS原生API调用的接入和维护。

## 使用说明
#### ULogin
参见 ULoginTest.cs

#### UPay
参见代码 UPayExample.cs

## 详细文档
[HomePage](https://git.dhgames.cn/svr_comm/u3ddhcore)

[ULogin 飞书文档](https://ywac8kumh6.feishu.cn/docs/doccnuSrBDlgDRjEbujnDWLSjIb#)

[UPay 飞书文档](https://ywac8kumh6.feishu.cn/docs/doccnCSfo2yKiRx3zJMy9d7MSSe#)

[iOS本地化 飞书文档](https://dhgames2011.feishu.cn/docs/doccnDo8rFF4VzutQtkOJQ40ycc#)

## ChangeLog
#### 0.0.1
实现一下功能：
1. 游客、Google、Facebook 登陆/登出；
2. 自动登陆；
3. 添加UPay功能

#### 0.0.2
1. 添加UPay示例代码 UPayExample.cs
2. ULogin、UPay单个模块测试通过；

#### 1.0.0
1. 修复消耗流程被打断，引发的必须再次登录才能获得奖励问题；
2. ULogin开发者面板，新增 "Custom Create Dev Account" 功能，允许手动添加账户Id；用于挤号相关测试；
3. 简化ULogin使用逻辑，不再需要添加ULogin的prefab，现在直接调用API即可；
4. 添加Fake支付平台，用于在Unity Editor测试接入逻辑；Fake测试成功，不代表Google/Apple等平台的测试结果，真实支付还是需要打包测试；
5. 通过功能测试和集成测试；

#### 1.0.1
1. 修改namespace，避免冲突

#### 1.0.2
1. 移除错误的Debug代码；

#### 1.0.3
1. 移除smantifraud.aar,统一通过打包流程工具添加依赖；

### 1.0.4
1. 添加第三方统计事件接口；

### 1.0.5
1. 修复命名空间错误

### 1.0.6
1. 添加打开客服系统的接口

### 1.0.7
1. 为了BI上传数据，添加GetPayPlatformName接口；

### 1.0.8
1. 为了区别是否绑定的状态，添加VisitorBindPlat接口；

### 1.0.9
1. 添加注销绑定弹出账号选择逻辑；
2. 添加直接使用账号登录逻辑ULogin.AccountIDLogin(accountId)；

### 1.0.10
1. 添加DeviceUtility.GetActivityStartFlag()方法，用于返回当前应用的打开方式，点击通知打开/点击icon打开；

### 1.0.11
1. 修复在一次性登录id时，不能删除账号问题；

### 1.0.12
1. 添加获取上一次登录信息的API（Token和LoginType信息）

### 1.0.13
1. 添加复制粘贴功能CopyToClipboard和PasteTextByClipboard;

### 1.0.14
1. 添加基础模块到NPM中，可以直接打包测试版本；

### 1.0.15
1. 添加获取系统语言的接口GetLanguage；

### 1.0.16
1. 修复测试模式下，横屏竖屏切换问题；

### 1.0.17
1. 修复测试模式下，横屏竖屏切换，引发的crash问题；

### 1.0.18
1. 修复dev模式下，白屏切换问题

### 1.1.0
1. 添加ios 支付逻辑接口

### 1.1.1
1. 修复ios编译错误

### 1.1.2
1. 添加IOSBuildSettings编译配置工具；
2. 暂时添加第三方依赖库，统一打包流程后，会删除第三方依赖库，只保留基础依赖；
3. 添加apple id 和 facebook 登录模式；

### 1.1.3
1. apple id 登录和ios支付基础demo测试通过；

### 1.1.4
### 1.1.5
1. 移除fb登录库，目前不需要，后续会通过cocopod安装使用；

### 1.1.6
1. 移除重复的数美sdk；

### 1.1.7
1. 修复ios透传订单号丢失问题；

### 1.1.8
1. 修复ios bitcode编译兼容问题；

### 1.2.0
1. 添加兼容Lua版本的第三方事件接口，FirebaseEventLogForLua、AppflyerEventLogForLua、FacebookEventLogForLua；
2. 拆分支付初始化接口，InitializeStore、InitializePlayer是两个初始化接口，详细说明，参见使用文档；

### 1.2.1
1. 添加基础权限申请框；

### 1.2.2 
1. 修复FB手动上报的单位，修改为元；

### 1.2.3
1. 修复unity导出ios工程的失败问题；

### 1.2.4
1. 添加社区接口；
2. 添加请求登录中心的配置的接口；

### 1.2.5
1. 移除数美SDK需要的隐私权限READ_PHONE_STATE，READ_EXTERNAL_STORAGE，WRITE_EXTERNAL_STORAGE已经和官方确认过，可以删除；

### 1.2.6
1. 修复社区红点回调问题，项目无需修改；

### 1.2.7
1. 修复社区红点回调问题，在检测红点接口中添加了checkURL数据项，需要配置；

### 1.2.8
1. 修复rn客服；

### 1.2.9
1. 添加ios版本社区和rn客服依赖库；
2. 更新ios数美sdk到3.0.6；

### 1.2.9
### 1.2.10
1. 添加ios版本社区和rn客服依赖库；
2. 更新ios数美sdk到3.0.6；
3. 注意：数美sdk 3.0.6版本不支持bitcode，需要在xcode中关闭bitcode；

### 1.2.11
1. 修复rn客服报错问题；

### 1.2.12
1. Ulogin.Initialize方法添加了game_cd 参数；
2. 添加DHGameSctivityUtil.RequestIOSAtt接口和回调函数DHGameActivityUtil.OnRequestIOSAttComplete，用来处理ios14的ATT请求；
3. 添加远程通知功能
4. 添加Facebook登录和数据统计功能 （项目侧无API改动）
5. 添加AppsFlyer数据统计功能（项目侧无API改动）

### 1.2.13
### 1.2.14
### 1.2.15
1. 增加iOS平台本地化组件，使用方法参考[iOS本地化 飞书文档](https://dhgames2011.feishu.cn/docs/doccnDo8rFF4VzutQtkOJQ40ycc#)
2. 解决宏定义未起效导致的Xcode编译失败的问题（项目侧调用UpdateXcodeProject.CheckNativeCoreValid）

### 1.2.16
1. 添加修改包名工具；

### 1.2.17
1. 添加BuglySDK,使用时激活BuildSetting中enableBugly同时配置AppId和AppKey；
2. 添加Bugly测试接口，使用时调用DHGameActivityUtil.MainThrowable()，需要在BuildSetting中激活debugBugly；
3. 添加跳转设置界面的通用弹窗，使用时调用DHGameActivityUtil.ShowAlertView("提示","前往设置界面打开网络权限","确定","取消");
4. 移除BuildSetting中google和firebase选项；
5. 修复无法获取推送中DeviceToken的问题；

### 1.2.18
1. 发布时间：2021.3.24
2. 添加apple支付，验证订单时返回错误码3以及处理逻辑，直接完成订单，不发放奖励（项目无需修改）；

### 1.2.19
### 1.2.20
1. 发布时间: 2021.3.26
2. 修复强制编译问题；
3. 修复编译xcode工程的swift version 问题；

### 1.2.21
1. 发布时间: 2021.3.27
2. 修复RN Bundle设置被拒审问题；

### 1.2.22
1. 发布时间: 2021.3.31
2. 增加本地token登陆接口，ULogin.LocalTokenLogin传入accountId和expireTime；需要在development build下调用，否则会抛出异常。

### 1.2.23
1. 发布时间: 2021.4.2
2. 修复GetGoogleAdvertisingID获取不到问题；

### 1.2.24
### 1.2.25
1. 发布时间: 2021.4.16
2. 添加UPay中palyer信息未正确初始化情况下支付失败的回调，同时player信息未初始化正确的情况下不会弹出原生支付界面。
3. 添加iOS平台的Firebase SDK接入，支持自定义事件统计；如果在Android平台接入了firebase自定义事件，iOS将会同步Android平台的自定义事件统计。
4. 添加Firebase配置，接入Firebase 需要在BuildSetting中选择Firebase。
5. 修复iOS导出工程会在UPM更新后无法正确识别宏定义，从而导致打包失败的问题。
6. 修复UPM依赖不正确，导致第一次导入报错的问题。

### 1.2.26
1. 发布时间: 2021.4.22
2. 修改vsn获取为Tcp方式。

### 1.2.27
1. 发布时间: 2021.4.29
2. 替换Android原生接口层aar，升级数美SDK版本2.9.4->3.0.6，项目侧无需更改。
3. 优化原生日志控制接口，logout接口回调，项目侧无需更改。
4. 更新IOS FacebookSDK到9.2.0，更新IOS AppflyerSDK到6.2.6，项目侧无需更改。
5. 增加Tcp vsn获取自动重试接口，默认无重试次数。
6. 增加Tcp vsn获取超时设置接口，默认超时时间6秒。
7. 增加获取LoginCenter配置自动重试接口，默认无重试次数。
8. 增加获取LoginCenter配置超时设置接口，默认超时时间6秒。

### 1.2.28
1. 发布时间：2021.5.7
2. 移除调试信息。

### 2.0.0
#### 新特性
1. ULogClient:增加ULog日志上报功能，拥有日志上报、日志上报重试以及本地存储功能。
2. DHBestHttp:增加对BestHttp的支持。
3. DHBestHttp:增加了Dns解析策略，在本地Dns解析失败的情况下会依次使用GoogleDns和TencentDns进行解析。
4. DHBestHttp增加了Http连接时Tcp择优策略，优先选择连接最快的IP。
2. Usdk:增加Usdk基础模块，用于管理Usdk生命周期，同时共享参数到各个功能模块。
3. Usdk:增加新Usdk接入文档，[文档目录传送门](https://dhgames2011.feishu.cn/docs/doccnN67T98mwZ7MlmZmtxMWxjd#O0BdAu)
4. Usdk:增加Usdk基础模块接入文档，用于快速接入SDK。
3. UPay:支持GooglePlay订阅升降级服务，需要在初始化商品时传入商品所属组名称。
3. EventSystem:新增事件系统，对注册和反注册通过标签自动化。对之前流程进行缩减，统一了对原生层的调用和回调。
3. DHUtility:新增自定义Json序列化和时间戳获取工具。
1. Exit:对退出流程添加了二次弹窗确认。
1. Chat:新增聊天组件，支持公频聊天和私聊。


#### 优化项
1. Login:优化了登录流程。

#### 接口变更
1. Usdk:增加接口Init，用于初始化Usdk。
1. ConfigurationBuilder:不需要设置PayServerUrl，使用无参构造函数。
1. UPay:InitializePlayer弃用，Usdk内部自动调用。
1. DHGameActivityUtil:OnSocialHasNewsComplete弃用，变更为Usdk.Subscribe注册回调函数。
1. DHGameActivityUtil:RoleCreated弃用，变更为DH.Usdk.RoleCreated()。
1. DHGameActivityUtil:RoleLevelUp弃用，变更为DH.Usdk.RoleLevelUp()。
1. DHGameActivityUtil:InitCustomerService弃用，Usdk内部自动调用。
1. DHGameActivityUtil:OpenCustomerService弃用，请使用DH.Usdk.CallService(Usdk.Customer.Open)。
1. DHGameActivityUtil:InitSocial弃用，Usdk内部自动调用。
1. DHGameActivityUtil:OpenSocial弃用，请使用DH.Usdk.CallService(Usdk.Social.Open)。
1. DHGameActivityUtil:CheckSocialHasNews弃用，请使用DH.Usdk.CallService(Usdk.Social.IsRedPoint)。
1. ULogin.Initialize弃用，Usdk内部自动调用。
1. UNetUtility.RequestVsn弃用，请使用DH.Usdk.Config.RequestVsn。
1. DHGameActivityUtil.OnSocialHasNewsComplete弃用，请使用Usdk.Subscribe(Usdk.SocialCallback.IsRedPoint,Action<string> callback)注册回调。
1. DHGameActivityUtil.OnShowNativeExitWindowComplete，请使用Usdk.Subscribe(Usdk.Utility.ShowExitDialogCallback,Action<string> callback)注册回调。
1. DHGameActivityUtil.OnSocialCloseComplete，请使用Usdk.Subscribe(Usdk.SocialCallback.Close,Action<string> callback)注册回调。
1. DHGameActivityUtil.OnCustomerCloseComplete，请使用Usdk.Subscribe(Usdk.CustomerCallback.Close,Action<string> callback)注册回调。
1. DHGameActivityUtil.OnCustomerHasNewsComplete，请使用Usdk.Subscribe(Usdk.CustomerCallback.IsRedPoint,Action<string> callback)注册回调。
1. DHGameActivityUtil.OnRequestIOSAttComplete，请使用Usdk.Subscribe(Usdk.Utility.RequestAttCallback,Action<string> callback)注册回调。
1. ULogin.Initialize弃用，Usdk内部自动调用该接口。
1. ConfigurationBuilder.ConfigurationBuilder弃用，不再需要对Pay server url进行设置，由Usdk自动在请求LoginCenterConfig完成后初始化，请使用不带参数的构造函数。
1. Chat:新增打开公频聊天接口Usdk.CallService(Usdk.Chat.Open, "")。
1. Chat:新增打开私聊接口Usdk.CallService(Usdk.Chat.PmOpen, pmJson)。
1. Chat:新增聊天红点状态接口Usdk.Subscribe(Usdk.ChatCallback.IsRedPoint, HasChatNewsCallback)。
1. Chat:新增聊天关闭回调接口Usdk.Subscribe(Usdk.ChatCallback.Close, CloseChatCallback);
#### Bug修复

### 2.1.0
#### 新特性
1. Usdk:增加接口CallFunction，获取原生层提供的辅助功能，比如获取usdkId、toutiaoId等功能。


#### 优化项
1. UPay:优化商店初始化流。
1. UPay:优化商店商品初始化流程。

#### Bug修复
1. 修复日志系统格式不正确，导致无法正确识别userInfo和deviceInfo的问题