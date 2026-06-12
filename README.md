# 風子養成記 (Raising Windy : The Journey of a Tropical Cyclone)
![LanguageScene](Readme/LanguageScene.jpg)

## 使用套件
### 多語言
* Localization 1.5.9  
[【Unity 实用工具篇】| 游戏多语言解决方案，官方插件Localization 实现本地化及多种语言切换](https://blog.csdn.net/zhangay1998/article/details/134940651)

## 測試工具
### 熱帶氣旋生成場景(FormationScene)
第一個Canvas下有個**CloudTester**物件，開啟後先選擇選轉方向，再按下**SetCloud**後即可直接測試畫圈功能(以白色方塊顯示)，會顯示畫圈的路徑和畫出的圓的中心點(綠色方塊)；要重設該畫面時(清空場上物件)，請按下**Reset**

**正式編譯前請先關閉該物件。**
![圖](Readme/螢幕擷取畫面%202026-02-10%20232512.jpg "icon")

# 結算時的特效對應
<table>
    <tr>
        <td></td>
        <td><b>熱帶氣旋等級</td><td><b>特效等級</td>
    </tr>
    <tr>
        <td>颱風</td><td style="text-align: center">輕度(1)</td><td rowspan="3" style="text-align: center">1</td>
    </tr>
    <tr>
        <td>颶風</td><td style="text-align: center">1</td>
    </tr>
    <tr>
        <td>氣旋</td><td style="text-align: center">1</td>
    </tr>
    <tr>
        <td>颱風</td><td style="text-align: center">中度(2)</td><td rowspan="3" style="text-align: center">2</td>
    </tr>
    <tr>
        <td>颶風</td><td style="text-align: center">2~3</td>
    </tr>
    <tr>
        <td>氣旋</td><td style="text-align: center">2~3</td>
    </tr>
        <tr>
        <td>颱風</td><td style="text-align: center">強烈(3)</td><td rowspan="3" style="text-align: center">3</td>
    </tr>
    <tr>
        <td>颶風</td><td style="text-align: center">4~5</td>
    </tr>
    <tr>
        <td>氣旋</td><td style="text-align: center">4~5</td>
    </tr>
</table>