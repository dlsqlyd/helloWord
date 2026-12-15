## DataTable
DataTable是由基础平台中心提供的用于c#开发的数据档读取工具。
1. 提供统一的多语言文本读取接口，同时接入了中台AssetsManager组件。
2. 提供数据档读取接口
3. 提供数据档类导出模板及测试用例

## 使用说明
1. 当前语言初始化及切换语言时需要调用 DataTableManager.LanguageChanged 传入语言key
2. 需要创建对应数据档类的对象，通过数据档类对象来获得一条数据。详情参考 TemplateTest.cs 脚本

## 详细文档
[HomePage](https://git.dhgames.cn/svr_comm/u3ddhcore)

[设计文档](https://dhgames2011.feishu.cn/wiki/wikcndrNsEeeHActOuZTAqWdUae)

[多语言Key参考](https://dhbi.yuque.com/books/share/4288a34b-55ff-4560-8c67-0a784896b3cb/mqh3ou?inner=ukJlp)

## ChangeLog
### 0.0.1
1. 基础版本
### 0.0.2
1. 增加load配置的配置器，解耦对Unity引擎相关的空间引用
### 0.0.3
1. 增加程序集
### 0.0.4
1. 增加数据档获取所有元素API，获取到的为ReadOnlyList.
### 0.0.5
1. 增加打印的log
### 0.0.6
1. 增加2个获取的接口
### 0.0.7
1. 去掉错误的参数
### 0.0.8
1. 语言改变时的回调的弱引用改为接口对象
### 0.0.9
1. 增加接口
### 0.0.10
1. 增加接口实现
### 0.0.11
1. lazy mode下获取data列表报空错误修改
### 0.1.0
1. 增加异步加载接口
### 0.1.3
### 0.1.4
1. 移除NewtonSoft链接库

### 0.1.5
1. 添加微信小游戏默认支持中文cn

### 0.1.6
### 0.1.7
1. 添加MessagePack支持
2. 添加缺失依赖关系