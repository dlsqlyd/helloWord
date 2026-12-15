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
