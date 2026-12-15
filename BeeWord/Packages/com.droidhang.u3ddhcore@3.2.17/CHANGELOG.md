

## 1.0.0

实现一下功能：
1. 网络线程管理
2. 心跳
3. 重连
4. 域名解析，IP选择

## 1.0.1
1. 添加文档链接

## 1.0.2
1. 修改重连机制，重联不再需要RoleId，移除IGameInfoProvider接口
2. 添加连接超时机制UNetConnectConfiguration.ConnectTimeout，默认30s
3. 添加服务器消息补发机制

## 1.0.3
1. 修复版本号错误
2. 添加重连增量尝试机制，每次尝试重连时间间隔如下5s，10s，20s
3. 测试域名创建连接
4. 启用了StatusChange消息类型，用于项目监听连接状态改变；可以做一些连接断开事件

## 1.0.4
1. 修复消息压缩问题（严重）；
2. 优化了示例代码UNetTestExample.cs的代码，简化了StatusChange类型消息的处理；

## 1.0.5
1. 抛出Reconnecting状态改变消息，同时配合修改了示例代码UNetTestExample.cs；

## 1.0.6
1. ServerRefuseReconnect 添加服务器拒绝重连状态码，收到这个错误码，关闭连接，重新登录

## 1.0.7
以前版本统一抛出的UNetErrorCode.PeerDisconnect消息，拆分出三个更加详细的异常消息，项目可以根据详细的消息类型，做更加准确的处理
1. 添加 UNetErrorCode.ServerRefuseReconnect : 服务器拒绝客户端的重连请求，需要关闭连接，重新登录
2. 添加 UNetErrorCode.ServerKickNtfClient : 服务端需要强制踢玩家下线时会向客户端发送该消息，客户端在收到该消息时应该主动断开tcp连接
3. 添加 UNetErrorCode.OtherDeviceLogin : 其他人登陆同角色时，老的连接会收到挤号消息并主动断开连接。客户端在收到该消息后应提示玩家并返回登陆界面

## 1.0.8
1. 添加GetConnectIP(connectId)，为了BI统计方便；后续集成ULog后，会移除

## 1.0.9

1. 添加UNet调试面板；
2. 添加心跳包发送等待时间，超过最大发送时间，造成重连的逻辑：例如，由于某种原因造成网络线程暂停一定时间；

## 1.0.10
1. 添加心跳包同步UGate服务器时间的功能。使用HeartBeatMessage消息类型中的HeartbeatSyncTimestamp同步，使用示例参考：UNetTestExample.cs或MultipleConnectExample.cs;
2. 取消消息缓存限制，现在只要创建连接，不调用UNetClient.Close()关闭连接，都可以缓存消息；等待重连成功后，继续发送；
3. 将重连成功的认定，调整到客户端服务器同步丢失消息完成之后；

### 1.0.11
1. 修复changelog没有对齐服务器版本问题；
2. 对齐服务器版本：Ugate ：1.1.0；UDB：1.1.0

### 1.0.12
1. 添加直接vsn获取接口，简化vsn操作；

### 1.0.13
1. 修复调试面板消息恢复问题；

### 1.0.14
1. 修复网络线程造成的发热问题；

### 1.0.15
1. 使用事件信号量，修复网络线程的CPU跑满问题；

### 2.0.0
1. 发布时间:2021.5.18
2. 增加BestHttp库，支持ip择优选择，支持Google和Tencent dns解析。
3. 增加Google和Tencent DNS解析。
4. 增加ULogClient用于上报日志到BI，接入文档：https://dhgames2011.feishu.cn/docs/doccnEmvSH33BVOku8lGjRipHtc
5. 增加异步连接接口UNetClient.ConnectAsync

### 2.0.1
1. 修复ULogClient urlencode错误的问题
1. 修复ULogClient多线程模式下初始化异常的问题

### 2.1.0
1. 恢复弃用的接口用于适配登陆后热更新策略
1. 优化ULogClient更新策略
1. 修复日志系统数据格式问题

### 2.1.1
### 2.1.2
1. ULogClient新增数据统计日志，用于统计日志上传情况
2. 优化日志多线程兼容性

### 2.1.4
1. 修复IL2Cpp Url decode报错的问题

### 3.0.0
1. 存在不兼容的代码修改，目前只支持gogate服务器，使用ugate的项目需要使用2.x.x版本
2. 修改重连后反序列化方式，由Encoding.UTF8.GetBytes()修改为了Convert.Convert.FromBase64String()
3. 修复重连后反序列化消息错误的问题，该BUG可能导致lua层pb.decode结果为nil

### 3.0.1
1. 增加iOS与Android平台告警日志上报
2. UNetClient新增API：ReadMessageAsync，用于直接读取网络消息；直接使用了线程安全的容器返回结果，不再需要主线程同步

### 3.0.2
1. ULogClient增加API：SetHotUpdateVersion用于设置热更新版本
2. ULogClient增加RAM和CPU硬件信息字段

### 3.0.3
1. ULogClient增加UserInfo缓存

### 3.0.4
1. ULogClient增加GPU内存大小、Shader版本以及GPU名称的数据统计

### 3.0.5
1. ULogClient去除RetrySendFlexibleLog中主线程ID对比的断言,该部分逻辑可以在子线程进行
2. ULogClient增加pixel_info信息，用于统计玩家设备对于ASTC贴图压缩格式的支持程度
3. ULogClient修改UserInfo中platform字段在iOS平台的值为IOS，AOD更新时需要和BI同步

### 3.0.6
1. Vsn增加disableApkDownload字段,用于IH项目控制应用内Apk下载（json消息，对于不使用的项目无影响）。

### 3.0.7
1. 移除NativeCore组件EventDispatcher日志
2. 优化日志级别，Usdk already initialized日志级别从error调整到warning
3. 移除ULogin内部调试日志，使用DHLog.Debug输出日志

### 3.0.8
1. 修复服务器踢人时，断开连接的消息先于踢人消息回调到项目组，导致项目组无法正常处理踢人回调。
2. 移动zlibnet.dll链接库到UNet内部，项目组更新后需要删除原有的链接库

### 3.0.9
1. 去除 UNetTestExample 对Usdk的引用
2. 移动zlib.net链接库到Plugins目录
3. 取消ULogClient Editor模式下存储操作，防止AOD部分开发会有卡顿
4. 增加对Unity 2018版本的ASTC格式支持情况上报
5. ULog异常日志上报增加StackTrace

### 3.0.10
1. 增加sqlite Windows 32位系统支持

### 3.0.15
1. ULog支持Windows平台

### 3.0.16
1. 修复OtherDeviceLogin时，断开连接的消息先于OtherDeviceLogin消息回调到项目组，导致项目组无法正常处理回调。
2. 优化ULogClient默认GameCode为2006，防止在未初始化成功的情况下发生异常的日志上报到其他项目。
3. ULogClient内部增加Windows平台的platform值，用于QQ游戏大厅日志上报。

### 3.0.17
1. ULogClient.Init增加重载函数用于适配老版本NativeCore。

### 3.0.18
1. ULogClient修改Windows平台下日志数据库目录为StreamingAssets目录

### 3.0.19
1. UNet错误信息增加服务器地址、连接域名和解析时间字段，方便日志上报
2. 获取热更新配置阶段增加网络日志上报
3. UNet DNS解析增加超时机制，复用连接超时时间作为DNS解析时间
4. UNet修复Dns解析出错时，消息无法传递到项目组的问题
5. Vsn增加字段speedCheckFile用于服务器配置cdn测速文件名称
6. ULog底层将原生日志上报全部降低到中优先级及以下

### 3.0.20
1. 修复sdk_login事件上报时机不对问题
2. 增加新版本BI日志上报API，用于上报除开event以外的日志，包含info/warning/error/fatal三个级别日志
3. UNet底层自动上报dns解析以及连接情况日志，项目可以不再单独上报
4. 修复UNet在Dns未解析成功的情况下，尝试获取内部RemoteIp报错的问题

### 3.0.21
1. 优化BI error和fatal日志deviceInfo上报方式

### 3.0.22
1. 优化GameCode初始化时机，防止上报到2006

### 3.0.24
1. 修复日志上报代码裁剪问题

### 3.0.25
1. 增加日志用于监控Windows日志报错问题

### 3.0.26
1. Andoid iOS原生增加上报event API

### 3.0.27
1. 修改Windows平台ULog数据库存放路径为exe同级目录，不再使用StreamingAssetsPath，防止编辑器下的数据影响
2. 增加日志上报容错，日志反序列化失败后直接丢弃数据，不再重新发送

### 3.2.0
1. 增加ULog对Web平台的支持

### 3.2.1
1. 修复宏定义编译问题

### 3.2.2
1. 添加websocket支持库

### 3.2.3
1. 修复异步任务书写异常；

### 3.2.4
1. 修复锁屏后由于重复回调造成的卡死问题

### 3.2.5
1. 为android支付添加条件编译，可以剔除非必要依赖

### 3.2.6
1. SDK初始化日志增加UserInfo信息，只用于初始化

### 3.2.7
### 3.2.8
1. 增加Preserve字段，用于解决微信小游戏端代码裁剪问题

### 3.2.9
1. 增加自定义传入extend字段功能，主要针对AM项目的微信小游戏
2. 优化Web数据上传时的检查逻辑，防止无效的判断造成的额外消耗

### 3.2.10
1. 增加ULog preserve属性防止被裁剪

### 3.2.11
1. 修复WebGL平台未填充userInfo的问题

### 3.2.12
1. UNetErrorCode增加发送和接收字节数为0的错误码
2. UNetClient增加激活发送和接收字节数为0时自动重连标志位，项目组可以选择开启试用
3. Websocket增加日志上报功能
4. SocketError在开启自动重连后不再抛出错误到应用层
5. SocketError在开启自动重连后，增加单独的gate_socket_error日志上报
6. 日志上报增加reconnect_time字段，方便定位玩家连接成功或者失败的情况下的重连次数

### 3.2.13
1. 尝试修复微信小游戏平台，偶现ULog上报日志中，bunldId为空的情况;

### 3.2.14
1. 移除对Android JNI在非Android平台的依赖

### 3.2.15
### 3.2.16
### 3.2.17
1. BI日志DeviceInfo增加platform字段
2. UNet重连日志上报增加重连失败服务器ErrorCode以及反序列化重连消息失败的具体消息内容