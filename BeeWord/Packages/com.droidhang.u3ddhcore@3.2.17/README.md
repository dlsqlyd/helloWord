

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