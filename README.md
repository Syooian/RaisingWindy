# 風子養成記 (Raising Windy : The Journey of a Tropical Cyclone)
![LanguageScene](Readme/LanguageScene.jpg)

## 使用套件
### 多語言
* Localization 1.5.9  
[【Unity 实用工具篇】| 游戏多语言解决方案，官方插件Localization 实现本地化及多种语言切换](https://blog.csdn.net/zhangay1998/article/details/134940651)

## 測試工具
### 熱帶氣旋生成場景(FormationScene)
第一個Canvas下有個**Tester**物件，將該物件開啟後，即可看到各種測試功能按鈕。

![圖](Readme/TestMode1.jpg "icon")
![圖](Readme/TestMode2.jpg "icon")

下拉式選單選擇一個值(逆時針或順時針，不可選擇"無")，再按下**SetCloud**
按鈕後，即可直接啟動小積雲畫圓聚攏流程。
![圖](Readme/TestMode3.jpg "icon")

### 重設功能
要重設該畫面時(清空場上物件)，請按下**Reset**

### 注意事項
**正式編譯前請先關閉該物件。**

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