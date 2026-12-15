# dhgo_aics_gate

* 客服系统gate

测试环境
服务信息

- host:dev_dc1_pubvsn-dhgo_aics_gate-1
- ip:10.0.240.73
- port:7777
  配置:neo3内网 dhgo_aics_gate

生产环境
服务信息

- host:ali_cns_pub-dhgo_aics_gate-1
- ip:47.102.119.131
- port:7777
  配置:neo3外网 dhgo_aics_gate

- host:ali_cns_pub-dhgo_aics_gate-2
- ip:101.132.118.22
- port:7777
  配置:neo3外网 dhgo_aics_gate

###########目录结构描述
├── Readme.md                   
├── api                         
│ ├── aics.go //gate_service            
├── config   
│ ├── config.go       
├── constant                    
│ ├── err_code.go                  
│ ├── model.go                   
├── db                    
│ ├── redis.go //主要存Client连接  
├── handler  
│ ├── prometheus  
│ ├── └── prometheus.go //统计监测  
│ ├── web  
│ ├── └── ... //消息注册处理跨域等    
├── internal                         
│ ├── └── ... //rpc消息处理等                         
├── utils   
│ ├── ...      
├── pb   
│ ├── ... //proto   
├── main.go

本地编译  
直接go build -o xx

本地运行  
创建对应测试服实例名文件夹复制进去，./xx

部署发布

- git 上传代码
- 所有发布全部使用master分支最新代码，打tag发布
- 用gateway neo3内网/外网 操作部署 测试服/生产服

现有问题  
1.客户端上报超时错误，目前确定是运维那边全球加速，正常极小比例的超时报错。   
2.unreadCommentCount 因为目前客服系统会接入所有游戏，这个消息请求频率过高可能导致出现问题，先限制了客户端请求频率。

客户端协议

参考`web/model`

格式 `JSON`
请求`wsMsgInfo`

| 字段    | 类型             | 备注   |
|-------|----------------|------|
| cmd   | string         | 请求消息 |
| data  | Object(data)   | 数据   |

其中`wsMsgInfo`包含通用字段

| 字段    | 类型     | 备注                                        |
|-------|--------|-------------------------------------------|
| token | string | 鉴权token 格式为 stra.hmac_sha1(stra,"dhgame") |


返回`wsResp`

| 字段    | 类型             | 备注   |
|-------|----------------|------|
| cmd   | string         | 请求消息 |
| data  | Object(data)   | 数据   |

其中`wsResp.data`包含通用字段

| 字段          | 类型     | 备注   |
|-------------|--------|------|
| data.errno  | int    | 错误码  |
| data.errmsg | string | 错误信息 |

后续返回只整理了特殊字段

### cmd:sync

同步客服信息？

请求

| 字段             | 类型       | 备注             |
|----------------|----------|----------------|
| data.game      | string   | gameCD?        |
| data.bundle_id | string   | 包名             |
| data.sid       | string   | 区服id           |
| data.role_id   | string   | 角色id           |
| data.language  | string   | 语言，格式?         |
| data.vip       | string   | vip经验/等级？      |
| data.ico       | string   | 头像             |
| data.name      | string   | 玩家名字           |
| data.time      | string   | 登录时间？          |
| data.msg_num   | int      | 消息数量？          |

返回

| 字段            | 类型                                   | 备注     |
|---------------|--------------------------------------|--------|
| data.has_work | bool                                 | 是否有工单？ |
| data.chat_msg | array([CommentInfo](#CommentInfo))   | 聊天内容   |

### cmd:history_chat

历史聊天记录

请求

| 字段             | 类型      | 备注        |
|----------------|---------|-----------|
| data.time      | string  | 登录时间？     |
| data.msg_num   | int     | 消息数量？     |

返回

| 字段            | 类型                                 | 备注     |
|---------------|------------------------------------|--------|
| data.chat_msg | array([CommentInfo](#CommentInfo)) | 聊天内容   |

### cmd:player_comment

玩家发言?

请求

| 字段            | 类型     | 备注   |
|---------------|--------|------|
| data.comment  | string | 发言内容 |
| data.msg_type | string | 发言类型 |

返回

| 字段           | 类型     | 备注    |
|--------------|--------|-------|
| data.time    | string | 发言时间  |
| data.req_id  | string | 请求id  |

### cmd:cos_temp_token

云存储token

请求 - 空

返回

| 字段              | 类型                                    | 备注      |
|-----------------|---------------------------------------|---------|
| data.token_info | Object([CosTokenInfo](#CosTokenInfo)) | token信息 |

### cmd:welcome

请求 - 空

返回

| 字段           | 类型     | 备注    |
|--------------|--------|-------|
| data.welcome | string | 欢迎信息？ |

### cmd:service_work

服务工单？

请求 - 空

返回

| 字段          | 类型     | 备注    |
|-------------|--------|-------|
| data.type   | string | 工单类型？ |
| data.switch | bool   | 开关？   |

### cmd:form_info

表单信息

请求 - 空

返回

| 字段 | 类型 | 备注 |
|---------------|--------|--|
| data.question | string | 问题? |
| data.config | string | 配置信息 |

### cmd:post_evaluate

评价

请求

| 字段 | 类型 | 备注 |
|---------------|--------|--|
| data.id | int | 工单ID？ |
| data.score | array(int) | 评分 |

返回 - 空

### cmd:create_work

创建工单

请求 - 空

返回

| 字段           | 类型     | 备注    |
|--------------|--------|-------|
| data.welcome | string | 欢迎信息？ |

### cmd:read_comment

读消息

请求

| 字段 | 类型 | 备注 |
|---------------|--------|--|
| data.comment_ids | array(string) | 消息id |

返回 - 空

### 通用结构

### CommentInfo

| 字段        | 类型      | 备注     |
|-----------|---------|--------|
| content   | stirng  | 内容     |
| recv_type | int     | 收到类型？  |
| time      | string  | 消息时间   |
| name      | string  | 发送者名字  |
| ico       | string  | 发送者头像  |
| is_read   | bool    | 是否已读   |
| msg_type  | string  | 消息类型   |
| msg_id    | string  | 消息id   |

### CosTokenInfo

| 字段           | 类型                    | 备注     |
|--------------|-----------------------|--------|
| start_time   | int                   | 生效时间   |
| expired_time | int                   | 过期时间   |
| expiration   | string                | 到期？    |
| put_url      | string                | 什么链接？  |
| cred         | Object([Cred](#Cred)) | 证书信息   |

### Cred

| 字段              | 类型     | 备注      |
|-----------------|--------|---------|
| session_token   | string | token   |
| temp_secret_id  | string | 临时密钥id  |
| temp_secret_key | string | 临时密钥key |

