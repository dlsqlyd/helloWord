只适用于后缀是_ui或者_obj的预制体，需要先保存
自动生成UIBase,UIObject,UICell三个父类文件
没有对应的子类文件会自动生成子类并继承父类
对应的预制体节点自动拖拽
e_前缀表示这个节点需要脚本序列化，后缀需要有_txt、_img等
生成完毕后退出预制体在进入
_img : Image
_btn : UIClickEvent
_txt : TextMeshProUGUI
_text : Text
_scroll : REScrollRectBase
_go : GameObject
_obj : UIObject
_cell :BaseCell
_state : UIState
_slider: Slider
_uscroll: ScrollRect
_rtf: RectTransform
_cimg: CircleImage
_effect: UIEffect

e_safe_go : 自动生成刘海屏适配代码

若里面有其他预制体无法自动拖拽会报错(Broken text PPtr in file)，手动拖拽一遍即可解决报错