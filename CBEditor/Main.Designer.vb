Namespace CBEditor
    Partial Class MainForm
        ''' <summary>
        ''' 設計工具所需的變數。
        ''' </summary>
        Private components As System.ComponentModel.IContainer = Nothing

        ''' <summary>
        ''' 清除任何使用中的資源。
        ''' </summary>
        ''' <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso (components IsNot Nothing) Then
                components.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

#Region "Windows Form 設計工具產生的程式碼"

        ''' <summary>
        ''' 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        ''' 這個方法的內容。
        ''' </summary>
        Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MainForm))
            Me.toolStrip1 = New System.Windows.Forms.ToolStrip()
            Me.新增NToolStripButton = New System.Windows.Forms.ToolStripButton()
            Me.開啟OToolStripButton = New System.Windows.Forms.ToolStripButton()
            Me.儲存SToolStripButton = New System.Windows.Forms.ToolStripButton()
            Me.toolStripSeparator10 = New System.Windows.Forms.ToolStripSeparator()
            Me.關閉ToolStripButton = New System.Windows.Forms.ToolStripButton()
            Me.toolStripSeparator6 = New System.Windows.Forms.ToolStripSeparator()
            Me.列印PToolStripButton = New System.Windows.Forms.ToolStripButton()
            Me.剪下UToolStripButton = New System.Windows.Forms.ToolStripButton()
            Me.複製CToolStripButton = New System.Windows.Forms.ToolStripButton()
            Me.貼上PToolStripButton = New System.Windows.Forms.ToolStripButton()
            Me.toolStripSeparator7 = New System.Windows.Forms.ToolStripSeparator()
            Me.tsbUndo = New System.Windows.Forms.ToolStripButton()
            Me.tsbRedo = New System.Windows.Forms.ToolStripButton()
            Me.toolStripSeparator8 = New System.Windows.Forms.ToolStripSeparator()
            Me.toolStripLabel1 = New System.Windows.Forms.ToolStripLabel()
            Me.tbFindText = New System.Windows.Forms.ToolStripTextBox()
            Me.toolStripButton1 = New System.Windows.Forms.ToolStripButton()
            Me.toolStripButton2 = New System.Windows.Forms.ToolStripButton()
            Me.說明LToolStripButton = New System.Windows.Forms.ToolStripButton()
            Me.menuStrip1 = New System.Windows.Forms.MenuStrip()
            Me.檔案FToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.新增NToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.開啟OToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.toolStripSeparator = New System.Windows.Forms.ToolStripSeparator()
            Me.儲存SToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.另存新檔AToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.toolStripSeparator9 = New System.Windows.Forms.ToolStripSeparator()
            Me.關閉toolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.toolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
            Me.列印PToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.預覽列印VToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.toolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
            Me.結束XToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.編輯EToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.搜尋ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.取代ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.尋找下一筆ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.尋找上一筆ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.toolStripMenuItem1 = New System.Windows.Forms.ToolStripSeparator()
            Me.復原UToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.取消復原RToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.toolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
            Me.剪下TToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.複製CToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.貼上PToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.toolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
            Me.全選AToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.工具TToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.自訂CToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.選項OToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.說明HToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.內容CToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.索引IToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.搜尋SToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.按鈕說明ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.toolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator()
            Me.關於AToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.panelDown = New System.Windows.Forms.Panel()
            Me.panelRight = New System.Windows.Forms.Panel()
            Me.splitter1 = New System.Windows.Forms.Splitter()
            Me.splitter2 = New System.Windows.Forms.Splitter()
            Me.statusStrip1 = New System.Windows.Forms.StatusStrip()
            Me.lbContinueSignText = New System.Windows.Forms.ToolStripStatusLabel()
            Me.panelLeft = New System.Windows.Forms.Panel()
            Me.splitter3 = New System.Windows.Forms.Splitter()
            Me.toolStrip1.SuspendLayout()
            Me.menuStrip1.SuspendLayout()
            Me.statusStrip1.SuspendLayout()
            Me.SuspendLayout()
            ' 
            ' toolStrip1
            ' 
            Me.toolStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
            Me.toolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() { _
            Me.新增NToolStripButton, _
            Me.開啟OToolStripButton, _
            Me.儲存SToolStripButton, _
            Me.toolStripSeparator10, _
            Me.關閉ToolStripButton, _
            Me.toolStripSeparator6, _
            Me.列印PToolStripButton, _
            Me.剪下UToolStripButton, _
            Me.複製CToolStripButton, _
            Me.貼上PToolStripButton, _
            Me.toolStripSeparator7, _
            Me.tsbUndo, _
            Me.tsbRedo, _
            Me.toolStripSeparator8, _
            Me.toolStripLabel1, _
            Me.tbFindText, _
            Me.toolStripButton1, _
            Me.toolStripButton2, _
            Me.說明LToolStripButton})
            resources.ApplyResources(Me.toolStrip1, "toolStrip1")
            Me.toolStrip1.Name = "toolStrip1"
            ' 
            ' 新增NToolStripButton
            ' 
            Me.新增NToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
            resources.ApplyResources(Me.新增NToolStripButton, "新增NToolStripButton")
            Me.新增NToolStripButton.Name = "新增NToolStripButton"
            AddHandler Me.新增NToolStripButton.Click, AddressOf Me.新增NToolStripButton_Click
            ' 
            ' 開啟OToolStripButton
            ' 
            Me.開啟OToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
            resources.ApplyResources(Me.開啟OToolStripButton, "開啟OToolStripButton")
            Me.開啟OToolStripButton.Name = "開啟OToolStripButton"
            AddHandler Me.開啟OToolStripButton.Click, AddressOf Me.開啟OToolStripButton_Click
            ' 
            ' 儲存SToolStripButton
            ' 
            Me.儲存SToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
            resources.ApplyResources(Me.儲存SToolStripButton, "儲存SToolStripButton")
            Me.儲存SToolStripButton.Name = "儲存SToolStripButton"
            AddHandler Me.儲存SToolStripButton.Click, AddressOf Me.儲存SToolStripButton_Click
            ' 
            ' toolStripSeparator10
            ' 
            Me.toolStripSeparator10.Name = "toolStripSeparator10"
            resources.ApplyResources(Me.toolStripSeparator10, "toolStripSeparator10")
            ' 
            ' 關閉ToolStripButton
            ' 
            Me.關閉ToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            resources.ApplyResources(Me.關閉ToolStripButton, "關閉ToolStripButton")
            Me.關閉ToolStripButton.Name = "關閉ToolStripButton"
            AddHandler Me.關閉ToolStripButton.Click, AddressOf Me.關閉ToolStripButton_Click
            ' 
            ' toolStripSeparator6
            ' 
            Me.toolStripSeparator6.Name = "toolStripSeparator6"
            resources.ApplyResources(Me.toolStripSeparator6, "toolStripSeparator6")
            ' 
            ' 列印PToolStripButton
            ' 
            Me.列印PToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
            resources.ApplyResources(Me.列印PToolStripButton, "列印PToolStripButton")
            Me.列印PToolStripButton.Name = "列印PToolStripButton"
            ' 
            ' 剪下UToolStripButton
            ' 
            Me.剪下UToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
            resources.ApplyResources(Me.剪下UToolStripButton, "剪下UToolStripButton")
            Me.剪下UToolStripButton.Name = "剪下UToolStripButton"
            AddHandler Me.剪下UToolStripButton.Click, AddressOf Me.剪下UToolStripButton_Click
            ' 
            ' 複製CToolStripButton
            ' 
            Me.複製CToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
            resources.ApplyResources(Me.複製CToolStripButton, "複製CToolStripButton")
            Me.複製CToolStripButton.Name = "複製CToolStripButton"
            AddHandler Me.複製CToolStripButton.Click, AddressOf Me.複製CToolStripButton_Click
            ' 
            ' 貼上PToolStripButton
            ' 
            Me.貼上PToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
            resources.ApplyResources(Me.貼上PToolStripButton, "貼上PToolStripButton")
            Me.貼上PToolStripButton.Name = "貼上PToolStripButton"
            AddHandler Me.貼上PToolStripButton.Click, AddressOf Me.貼上PToolStripButton_Click
            ' 
            ' toolStripSeparator7
            ' 
            Me.toolStripSeparator7.Name = "toolStripSeparator7"
            resources.ApplyResources(Me.toolStripSeparator7, "toolStripSeparator7")
            ' 
            ' tsbUndo
            ' 
            Me.tsbUndo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
            resources.ApplyResources(Me.tsbUndo, "tsbUndo")
            Me.tsbUndo.Name = "tsbUndo"
            AddHandler Me.tsbUndo.Click, AddressOf Me.tsbUndo_Click
            ' 
            ' tsbRedo
            ' 
            Me.tsbRedo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
            resources.ApplyResources(Me.tsbRedo, "tsbRedo")
            Me.tsbRedo.Name = "tsbRedo"
            AddHandler Me.tsbRedo.Click, AddressOf Me.tsbRedo_Click
            ' 
            ' toolStripSeparator8
            ' 
            Me.toolStripSeparator8.Name = "toolStripSeparator8"
            resources.ApplyResources(Me.toolStripSeparator8, "toolStripSeparator8")
            ' 
            ' toolStripLabel1
            ' 
            Me.toolStripLabel1.Name = "toolStripLabel1"
            resources.ApplyResources(Me.toolStripLabel1, "toolStripLabel1")
            ' 
            ' tbFindText
            ' 
            resources.ApplyResources(Me.tbFindText, "tbFindText")
            Me.tbFindText.Name = "tbFindText"
            AddHandler Me.tbFindText.KeyDown, AddressOf Me.tbFindText_KeyDown
            ' 
            ' toolStripButton1
            ' 
            Me.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            resources.ApplyResources(Me.toolStripButton1, "toolStripButton1")
            Me.toolStripButton1.Name = "toolStripButton1"
            AddHandler Me.toolStripButton1.Click, AddressOf Me.toolStripButton1_Click
            ' 
            ' toolStripButton2
            ' 
            Me.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            resources.ApplyResources(Me.toolStripButton2, "toolStripButton2")
            Me.toolStripButton2.Name = "toolStripButton2"
            AddHandler Me.toolStripButton2.Click, AddressOf Me.toolStripButton2_Click
            ' 
            ' 說明LToolStripButton
            ' 
            Me.說明LToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
            resources.ApplyResources(Me.說明LToolStripButton, "說明LToolStripButton")
            Me.說明LToolStripButton.Name = "說明LToolStripButton"
            AddHandler Me.說明LToolStripButton.Click, AddressOf Me.說明LToolStripButton_Click
            ' 
            ' menuStrip1
            ' 
            Me.menuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
            Me.menuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() { _
            Me.檔案FToolStripMenuItem, _
            Me.編輯EToolStripMenuItem, _
            Me.工具TToolStripMenuItem, _
            Me.說明HToolStripMenuItem})
            resources.ApplyResources(Me.menuStrip1, "menuStrip1")
            Me.menuStrip1.Name = "menuStrip1"
            ' 
            ' 檔案FToolStripMenuItem
            ' 
            Me.檔案FToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() { _
            Me.新增NToolStripMenuItem, _
            Me.開啟OToolStripMenuItem, _
            Me.toolStripSeparator, _
            Me.儲存SToolStripMenuItem, _
            Me.另存新檔AToolStripMenuItem, _
            Me.toolStripSeparator9, _
            Me.關閉toolStripMenuItem, _
            Me.toolStripSeparator1, _
            Me.列印PToolStripMenuItem, _
            Me.預覽列印VToolStripMenuItem, _
            Me.toolStripSeparator2, _
            Me.結束XToolStripMenuItem})
            Me.檔案FToolStripMenuItem.Name = "檔案FToolStripMenuItem"
            resources.ApplyResources(Me.檔案FToolStripMenuItem, "檔案FToolStripMenuItem")
            ' 
            ' 新增NToolStripMenuItem
            ' 
            resources.ApplyResources(Me.新增NToolStripMenuItem, "新增NToolStripMenuItem")
            Me.新增NToolStripMenuItem.Name = "新增NToolStripMenuItem"
            AddHandler Me.新增NToolStripMenuItem.Click, AddressOf Me.新增NToolStripMenuItem_Click
            ' 
            ' 開啟OToolStripMenuItem
            ' 
            resources.ApplyResources(Me.開啟OToolStripMenuItem, "開啟OToolStripMenuItem")
            Me.開啟OToolStripMenuItem.Name = "開啟OToolStripMenuItem"
            AddHandler Me.開啟OToolStripMenuItem.Click, AddressOf Me.開啟OToolStripMenuItem_Click
            ' 
            ' toolStripSeparator
            ' 
            Me.toolStripSeparator.Name = "toolStripSeparator"
            resources.ApplyResources(Me.toolStripSeparator, "toolStripSeparator")
            ' 
            ' 儲存SToolStripMenuItem
            ' 
            resources.ApplyResources(Me.儲存SToolStripMenuItem, "儲存SToolStripMenuItem")
            Me.儲存SToolStripMenuItem.Name = "儲存SToolStripMenuItem"
            AddHandler Me.儲存SToolStripMenuItem.Click, AddressOf Me.儲存SToolStripMenuItem_Click
            ' 
            ' 另存新檔AToolStripMenuItem
            ' 
            Me.另存新檔AToolStripMenuItem.Name = "另存新檔AToolStripMenuItem"
            resources.ApplyResources(Me.另存新檔AToolStripMenuItem, "另存新檔AToolStripMenuItem")
            AddHandler Me.另存新檔AToolStripMenuItem.Click, AddressOf Me.另存新檔AToolStripMenuItem_Click
            ' 
            ' toolStripSeparator9
            ' 
            Me.toolStripSeparator9.Name = "toolStripSeparator9"
            resources.ApplyResources(Me.toolStripSeparator9, "toolStripSeparator9")
            ' 
            ' 關閉toolStripMenuItem
            ' 
            Me.關閉toolStripMenuItem.Name = "關閉toolStripMenuItem"
            resources.ApplyResources(Me.關閉toolStripMenuItem, "關閉toolStripMenuItem")
            AddHandler Me.關閉toolStripMenuItem.Click, AddressOf Me.關閉toolStripMenuItem_Click
            ' 
            ' toolStripSeparator1
            ' 
            Me.toolStripSeparator1.Name = "toolStripSeparator1"
            resources.ApplyResources(Me.toolStripSeparator1, "toolStripSeparator1")
            ' 
            ' 列印PToolStripMenuItem
            ' 
            resources.ApplyResources(Me.列印PToolStripMenuItem, "列印PToolStripMenuItem")
            Me.列印PToolStripMenuItem.Name = "列印PToolStripMenuItem"
            ' 
            ' 預覽列印VToolStripMenuItem
            ' 
            resources.ApplyResources(Me.預覽列印VToolStripMenuItem, "預覽列印VToolStripMenuItem")
            Me.預覽列印VToolStripMenuItem.Name = "預覽列印VToolStripMenuItem"
            ' 
            ' toolStripSeparator2
            ' 
            Me.toolStripSeparator2.Name = "toolStripSeparator2"
            resources.ApplyResources(Me.toolStripSeparator2, "toolStripSeparator2")
            ' 
            ' 結束XToolStripMenuItem
            ' 
            Me.結束XToolStripMenuItem.Name = "結束XToolStripMenuItem"
            resources.ApplyResources(Me.結束XToolStripMenuItem, "結束XToolStripMenuItem")
            AddHandler Me.結束XToolStripMenuItem.Click, AddressOf Me.結束XToolStripMenuItem_Click
            ' 
            ' 編輯EToolStripMenuItem
            ' 
            Me.編輯EToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() { _
            Me.搜尋ToolStripMenuItem, _
            Me.取代ToolStripMenuItem, _
            Me.尋找下一筆ToolStripMenuItem, _
            Me.尋找上一筆ToolStripMenuItem, _
            Me.toolStripMenuItem1, _
            Me.復原UToolStripMenuItem, _
            Me.取消復原RToolStripMenuItem, _
            Me.toolStripSeparator3, _
            Me.剪下TToolStripMenuItem, _
            Me.複製CToolStripMenuItem, _
            Me.貼上PToolStripMenuItem, _
            Me.toolStripSeparator4, _
            Me.全選AToolStripMenuItem})
            Me.編輯EToolStripMenuItem.Name = "編輯EToolStripMenuItem"
            resources.ApplyResources(Me.編輯EToolStripMenuItem, "編輯EToolStripMenuItem")
            ' 
            ' 搜尋ToolStripMenuItem
            ' 
            Me.搜尋ToolStripMenuItem.Name = "搜尋ToolStripMenuItem"
            resources.ApplyResources(Me.搜尋ToolStripMenuItem, "搜尋ToolStripMenuItem")
            AddHandler Me.搜尋ToolStripMenuItem.Click, AddressOf Me.搜尋ToolStripMenuItem_Click
            ' 
            ' 取代ToolStripMenuItem
            ' 
            Me.取代ToolStripMenuItem.Name = "取代ToolStripMenuItem"
            resources.ApplyResources(Me.取代ToolStripMenuItem, "取代ToolStripMenuItem")
            AddHandler Me.取代ToolStripMenuItem.Click, AddressOf Me.取代ToolStripMenuItem_Click
            ' 
            ' 尋找下一筆ToolStripMenuItem
            ' 
            Me.尋找下一筆ToolStripMenuItem.Name = "尋找下一筆ToolStripMenuItem"
            resources.ApplyResources(Me.尋找下一筆ToolStripMenuItem, "尋找下一筆ToolStripMenuItem")
            AddHandler Me.尋找下一筆ToolStripMenuItem.Click, AddressOf Me.尋找下一筆ToolStripMenuItem_Click
            ' 
            ' 尋找上一筆ToolStripMenuItem
            ' 
            Me.尋找上一筆ToolStripMenuItem.Name = "尋找上一筆ToolStripMenuItem"
            resources.ApplyResources(Me.尋找上一筆ToolStripMenuItem, "尋找上一筆ToolStripMenuItem")
            AddHandler Me.尋找上一筆ToolStripMenuItem.Click, AddressOf Me.尋找上一筆ToolStripMenuItem_Click
            ' 
            ' toolStripMenuItem1
            ' 
            Me.toolStripMenuItem1.Name = "toolStripMenuItem1"
            resources.ApplyResources(Me.toolStripMenuItem1, "toolStripMenuItem1")
            ' 
            ' 復原UToolStripMenuItem
            ' 
            Me.復原UToolStripMenuItem.Name = "復原UToolStripMenuItem"
            resources.ApplyResources(Me.復原UToolStripMenuItem, "復原UToolStripMenuItem")
            AddHandler Me.復原UToolStripMenuItem.Click, AddressOf Me.復原UToolStripMenuItem_Click
            ' 
            ' 取消復原RToolStripMenuItem
            ' 
            Me.取消復原RToolStripMenuItem.Name = "取消復原RToolStripMenuItem"
            resources.ApplyResources(Me.取消復原RToolStripMenuItem, "取消復原RToolStripMenuItem")
            AddHandler Me.取消復原RToolStripMenuItem.Click, AddressOf Me.取消復原RToolStripMenuItem_Click
            ' 
            ' toolStripSeparator3
            ' 
            Me.toolStripSeparator3.Name = "toolStripSeparator3"
            resources.ApplyResources(Me.toolStripSeparator3, "toolStripSeparator3")
            ' 
            ' 剪下TToolStripMenuItem
            ' 
            resources.ApplyResources(Me.剪下TToolStripMenuItem, "剪下TToolStripMenuItem")
            Me.剪下TToolStripMenuItem.Name = "剪下TToolStripMenuItem"
            AddHandler Me.剪下TToolStripMenuItem.Click, AddressOf Me.剪下TToolStripMenuItem_Click
            ' 
            ' 複製CToolStripMenuItem
            ' 
            resources.ApplyResources(Me.複製CToolStripMenuItem, "複製CToolStripMenuItem")
            Me.複製CToolStripMenuItem.Name = "複製CToolStripMenuItem"
            AddHandler Me.複製CToolStripMenuItem.Click, AddressOf Me.複製CToolStripMenuItem_Click
            ' 
            ' 貼上PToolStripMenuItem
            ' 
            resources.ApplyResources(Me.貼上PToolStripMenuItem, "貼上PToolStripMenuItem")
            Me.貼上PToolStripMenuItem.Name = "貼上PToolStripMenuItem"
            AddHandler Me.貼上PToolStripMenuItem.Click, AddressOf Me.貼上PToolStripMenuItem_Click
            ' 
            ' toolStripSeparator4
            ' 
            Me.toolStripSeparator4.Name = "toolStripSeparator4"
            resources.ApplyResources(Me.toolStripSeparator4, "toolStripSeparator4")
            ' 
            ' 全選AToolStripMenuItem
            ' 
            Me.全選AToolStripMenuItem.Name = "全選AToolStripMenuItem"
            resources.ApplyResources(Me.全選AToolStripMenuItem, "全選AToolStripMenuItem")
            AddHandler Me.全選AToolStripMenuItem.Click, AddressOf Me.全選AToolStripMenuItem_Click
            ' 
            ' 工具TToolStripMenuItem
            ' 
            Me.工具TToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() { _
            Me.自訂CToolStripMenuItem, _
            Me.選項OToolStripMenuItem})
            Me.工具TToolStripMenuItem.Name = "工具TToolStripMenuItem"
            resources.ApplyResources(Me.工具TToolStripMenuItem, "工具TToolStripMenuItem")
            AddHandler Me.工具TToolStripMenuItem.Click, AddressOf Me.工具TToolStripMenuItem_Click
            ' 
            ' 自訂CToolStripMenuItem
            ' 
            Me.自訂CToolStripMenuItem.Name = "自訂CToolStripMenuItem"
            resources.ApplyResources(Me.自訂CToolStripMenuItem, "自訂CToolStripMenuItem")
            ' 
            ' 選項OToolStripMenuItem
            ' 
            Me.選項OToolStripMenuItem.Name = "選項OToolStripMenuItem"
            resources.ApplyResources(Me.選項OToolStripMenuItem, "選項OToolStripMenuItem")
            ' 
            ' 說明HToolStripMenuItem
            ' 
            Me.說明HToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() { _
            Me.內容CToolStripMenuItem, _
            Me.索引IToolStripMenuItem, _
            Me.搜尋SToolStripMenuItem, _
            Me.按鈕說明ToolStripMenuItem, _
            Me.toolStripSeparator5, _
            Me.關於AToolStripMenuItem})
            Me.說明HToolStripMenuItem.Name = "說明HToolStripMenuItem"
            resources.ApplyResources(Me.說明HToolStripMenuItem, "說明HToolStripMenuItem")
            ' 
            ' 內容CToolStripMenuItem
            ' 
            Me.內容CToolStripMenuItem.Name = "內容CToolStripMenuItem"
            resources.ApplyResources(Me.內容CToolStripMenuItem, "內容CToolStripMenuItem")
            ' 
            ' 索引IToolStripMenuItem
            ' 
            Me.索引IToolStripMenuItem.Name = "索引IToolStripMenuItem"
            resources.ApplyResources(Me.索引IToolStripMenuItem, "索引IToolStripMenuItem")
            ' 
            ' 搜尋SToolStripMenuItem
            ' 
            Me.搜尋SToolStripMenuItem.Name = "搜尋SToolStripMenuItem"
            resources.ApplyResources(Me.搜尋SToolStripMenuItem, "搜尋SToolStripMenuItem")
            ' 
            ' 按鈕說明ToolStripMenuItem
            ' 
            Me.按鈕說明ToolStripMenuItem.Name = "按鈕說明ToolStripMenuItem"
            resources.ApplyResources(Me.按鈕說明ToolStripMenuItem, "按鈕說明ToolStripMenuItem")
            AddHandler Me.按鈕說明ToolStripMenuItem.Click, AddressOf Me.按鈕說明ToolStripMenuItem_Click
            ' 
            ' toolStripSeparator5
            ' 
            Me.toolStripSeparator5.Name = "toolStripSeparator5"
            resources.ApplyResources(Me.toolStripSeparator5, "toolStripSeparator5")
            ' 
            ' 關於AToolStripMenuItem
            ' 
            Me.關於AToolStripMenuItem.Name = "關於AToolStripMenuItem"
            resources.ApplyResources(Me.關於AToolStripMenuItem, "關於AToolStripMenuItem")
            AddHandler Me.關於AToolStripMenuItem.Click, AddressOf Me.關於AToolStripMenuItem_Click
            ' 
            ' panelDown
            ' 
            resources.ApplyResources(Me.panelDown, "panelDown")
            Me.panelDown.Name = "panelDown"
            ' 
            ' panelRight
            ' 
            resources.ApplyResources(Me.panelRight, "panelRight")
            Me.panelRight.Name = "panelRight"
            ' 
            ' splitter1
            ' 
            resources.ApplyResources(Me.splitter1, "splitter1")
            Me.splitter1.Name = "splitter1"
            Me.splitter1.TabStop = False
            ' 
            ' splitter2
            ' 
            resources.ApplyResources(Me.splitter2, "splitter2")
            Me.splitter2.Name = "splitter2"
            Me.splitter2.TabStop = False
            ' 
            ' statusStrip1
            ' 
            Me.statusStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
            Me.statusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() { _
            Me.lbContinueSignText})
            resources.ApplyResources(Me.statusStrip1, "statusStrip1")
            Me.statusStrip1.Name = "statusStrip1"
            ' 
            ' lbContinueSignText
            ' 
            Me.lbContinueSignText.Name = "lbContinueSignText"
            resources.ApplyResources(Me.lbContinueSignText, "lbContinueSignText")
            ' 
            ' panelLeft
            ' 
            resources.ApplyResources(Me.panelLeft, "panelLeft")
            Me.panelLeft.Name = "panelLeft"
            ' 
            ' splitter3
            ' 
            resources.ApplyResources(Me.splitter3, "splitter3")
            Me.splitter3.Name = "splitter3"
            Me.splitter3.TabStop = False
            ' 
            ' MainForm
            ' 
            resources.ApplyResources(Me, "$this")
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.Controls.Add(Me.splitter3)
            Me.Controls.Add(Me.splitter1)
            Me.Controls.Add(Me.panelDown)
            Me.Controls.Add(Me.panelLeft)
            Me.Controls.Add(Me.splitter2)
            Me.Controls.Add(Me.panelRight)
            Me.Controls.Add(Me.statusStrip1)
            Me.Controls.Add(Me.toolStrip1)
            Me.Controls.Add(Me.menuStrip1)
            Me.IsMdiContainer = True
            Me.MainMenuStrip = Me.menuStrip1
            Me.Name = "MainForm"
            AddHandler Me.FormClosing, AddressOf Me.MainForm_FormClosing
            AddHandler Me.Shown, AddressOf Me.MainForm_Shown
            Me.toolStrip1.ResumeLayout(False)
            Me.toolStrip1.PerformLayout()
            Me.menuStrip1.ResumeLayout(False)
            Me.menuStrip1.PerformLayout()
            Me.statusStrip1.ResumeLayout(False)
            Me.statusStrip1.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

        Private toolStrip1 As System.Windows.Forms.ToolStrip
        Private 新增NToolStripButton As System.Windows.Forms.ToolStripButton
        Private 開啟OToolStripButton As System.Windows.Forms.ToolStripButton
        Private 儲存SToolStripButton As System.Windows.Forms.ToolStripButton
        Private 列印PToolStripButton As System.Windows.Forms.ToolStripButton
        Private toolStripSeparator6 As System.Windows.Forms.ToolStripSeparator
        Private 剪下UToolStripButton As System.Windows.Forms.ToolStripButton
        Private 複製CToolStripButton As System.Windows.Forms.ToolStripButton
        Private 貼上PToolStripButton As System.Windows.Forms.ToolStripButton
        Private toolStripSeparator7 As System.Windows.Forms.ToolStripSeparator
        Private 說明LToolStripButton As System.Windows.Forms.ToolStripButton
        Private menuStrip1 As System.Windows.Forms.MenuStrip
        Private 檔案FToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private 新增NToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private 開啟OToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private toolStripSeparator As System.Windows.Forms.ToolStripSeparator
        Private 儲存SToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private 另存新檔AToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private toolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
        Private 列印PToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private 預覽列印VToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private toolStripSeparator2 As System.Windows.Forms.ToolStripSeparator
        Private 結束XToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private 編輯EToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private 復原UToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private 取消復原RToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private toolStripSeparator3 As System.Windows.Forms.ToolStripSeparator
        Private 剪下TToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private 複製CToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private 貼上PToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private toolStripSeparator4 As System.Windows.Forms.ToolStripSeparator
        Private 全選AToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private 工具TToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private 自訂CToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private 選項OToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private 說明HToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private 內容CToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private 索引IToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private 搜尋SToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private toolStripSeparator5 As System.Windows.Forms.ToolStripSeparator
        Private 關於AToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private panelDown As System.Windows.Forms.Panel
        Private panelRight As System.Windows.Forms.Panel
        Private splitter1 As System.Windows.Forms.Splitter
        Private splitter2 As System.Windows.Forms.Splitter
        Private statusStrip1 As System.Windows.Forms.StatusStrip
        Private lbContinueSignText As System.Windows.Forms.ToolStripStatusLabel
        Private 搜尋ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private 取代ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private toolStripMenuItem1 As System.Windows.Forms.ToolStripSeparator
        Private tbFindText As System.Windows.Forms.ToolStripTextBox
        Private toolStripButton1 As System.Windows.Forms.ToolStripButton
        Private toolStripButton2 As System.Windows.Forms.ToolStripButton
        Private 尋找下一筆ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private 尋找上一筆ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private toolStripLabel1 As System.Windows.Forms.ToolStripLabel
        Private 按鈕說明ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private tsbUndo As System.Windows.Forms.ToolStripButton
        Private tsbRedo As System.Windows.Forms.ToolStripButton
        Private toolStripSeparator8 As System.Windows.Forms.ToolStripSeparator
        Private panelLeft As System.Windows.Forms.Panel
        Private splitter3 As System.Windows.Forms.Splitter
        Private toolStripSeparator9 As System.Windows.Forms.ToolStripSeparator
        Private 關閉toolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private toolStripSeparator10 As System.Windows.Forms.ToolStripSeparator
        Private 關閉ToolStripButton As System.Windows.Forms.ToolStripButton
    End Class
End Namespace