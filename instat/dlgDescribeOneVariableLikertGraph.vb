' R-Instat
' Copyright (C) 2015-2017
'
' This program is free software: you can redistribute it and/or modify
' it under the terms of the GNU General Public License as published by
' the Free Software Foundation, either version 3 of the License, or
' (at your option) any later version.
'
' This program is distributed in the hope that it will be useful,
' but WITHOUT ANY WARRANTY; without even the implied warranty of
' MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
' GNU General Public License for more details.
'
' You should have received a copy of the GNU General Public License
' along with this program. If not, see http://www.gnu.org/licenses/.

Imports instat.Translations
Imports RDotNet

Public Class dlgDescribeOneVariableLikertGraph
    Private bFirstLoad As Boolean = True
    Private bReset As Boolean = True
    Private Shared bShowingGraph As Boolean = True
    Private bHistogramChecked As Boolean = False
    Private bCentreChecked As Boolean = False
    Private bLevelsValid As Boolean = True
    Private clsPlotOperator As New ROperator
    Private clsPlotFunction As New RFunction
    Private clsThemeFunction As New RFunction
    Private clsSummaryFunction As New RFunction
    Private clsGridLibrary As New RFunction
    Private clsDetachGrid As New RFunction
    Private clsDevOff As New RFunction
    Private clsGetDataFrame As New RFunction
    Private clsGetGroupingFunction As New RFunction
    Private clsLikertSummaryFunction As New RFunction
    Private clsDummyFunction As New RFunction
    Private ReadOnly strLayoutVertical As String = "Vertical"
    Private ReadOnly strLayoutHorizontal As String = "Horizontal"
    Private ReadOnly strLayoutWrap As String = "Wrap"

    Private Sub dlgDescribeOneVariableLikertGraph_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If bFirstLoad Then
            InitialiseDialog()
            bFirstLoad = False
        End If
        If bReset Then
            SetDefaults()
        End If
        SetRCodeForControls(bReset)
        bReset = False
        rdoGraph.Checked = bShowingGraph
        rdoSummary.Checked = Not bShowingGraph
        pnlGraph.Visible = bShowingGraph
        pnlSummary.Visible = Not bShowingGraph
        TestOKEnabled()
        autoTranslate(Me)
    End Sub

    Private Function GetDataFrameFunction(strDataFrame As String, strColumns As String, iCount As Integer) As RFunction
        Dim clsGetColumns As New RFunction
        clsGetColumns.SetRCommand("data_book$get_columns_from_data")
        clsGetColumns.AddParameter("data_name", Chr(34) & strDataFrame & Chr(34))
        clsGetColumns.AddParameter("col_names", strColumns)

        If iCount = 1 Then
            Dim clsDataFrame As New RFunction
            clsDataFrame.SetRCommand("data.frame")
            clsDataFrame.AddParameter(strColumns.Replace(Chr(34), "").Trim(), clsRFunctionParameter:=clsGetColumns, bIncludeArgumentName:=True)
            Return clsDataFrame
        End If

        Return clsGetColumns
    End Function

    Private Sub InitialiseDialog()
        ucrBase.iHelpTopicID = 758
        ucrBase.clsRsyntax.iCallType = 2
        ucrBase.clsRsyntax.bExcludeAssignedFunctionOutput = False

        ucrReceiverMultipleLikert.SetParameter(New RParameter("col_names", 1))
        ucrReceiverMultipleLikert.SetParameterIsRFunction()
        ucrReceiverMultipleLikert.Selector = ucrSelectorLikert
        ucrReceiverMultipleLikert.SetMeAsReceiver()
        ucrReceiverMultipleLikert.SetIncludedDataTypes({"factor", "ordered"})
        ucrReceiverMultipleLikert.strSelectorHeading = "Factors"

        ucrReceiverFacetBy.SetParameter(New RParameter("grouping", 1))
        ucrReceiverFacetBy.SetParameterIsRFunction()
        ucrReceiverFacetBy.Selector = ucrSelectorLikert
        ucrReceiverFacetBy.SetIncludedDataTypes({"factor", "ordered"})
        ucrReceiverFacetBy.strSelectorHeading = "Factors"
        ucrReceiverFacetBy.SetLinkedDisplayControl(lblFacetBy)

        ucrInputFacetLayout.SetItems({strLayoutVertical, strLayoutHorizontal, strLayoutWrap})
        ucrInputFacetLayout.SetDropDownStyleAsNonEditable()

        ucrPnlGraphType.AddRadioButton(rdoBar)
        ucrPnlGraphType.AddRadioButton(rdoHeat)
        ucrPnlGraphType.AddRadioButton(rdoDensity)
        ucrPnlGraphType.AddParameterValuesCondition(rdoBar, "type", Chr(34) & "bar" & Chr(34))
        ucrPnlGraphType.AddParameterValuesCondition(rdoHeat, "type", Chr(34) & "heat" & Chr(34))
        ucrPnlGraphType.AddParameterValuesCondition(rdoDensity, "type", Chr(34) & "density" & Chr(34))

        ucrChkIncludeHistogram.SetText("Label Histogram")
        ucrChkIncludeHistogram.SetParameter(New RParameter("include.histogram", 2))
        ucrChkIncludeHistogram.SetValuesCheckedAndUnchecked("TRUE", "FALSE")
        ucrChkIncludeHistogram.SetRDefault("FALSE")

        ucrChkCentre.SetText("Specify Centre")
        ucrNudCentre.SetParameter(New RParameter("center", 3))
        ucrNudCentre.Minimum = 2
        ucrNudCentre.Maximum = 4
        ucrNudCentre.Increment = 0.1
        ucrNudCentre.DecimalPlaces = 1
        ucrNudCentre.SetRDefault(2.5)
        ucrChkCentre.AddToLinkedControls(ucrNudCentre, {True}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True)
        ucrNudCentre.nudUpDown.ReadOnly = False

        ucrNudCentre.Visible = False
        ucrNudWrap.Visible = False

        ucrChkWrap.SetText("Label Width")
        ucrNudWrap.SetParameter(New RParameter("wrap", 4))
        ucrNudWrap.Minimum = 0
        ucrNudWrap.Maximum = 100
        ucrNudWrap.Increment = 1
        ucrNudWrap.DecimalPlaces = 0
        ucrNudWrap.SetRDefault(50)
        ucrChkWrap.AddToLinkedControls(ucrNudWrap, {True}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True)
        ucrNudWrap.nudUpDown.ReadOnly = False

        ucrChkLegend.SetText("Legend:")
        ucrChkLegend.AddToLinkedControls({ucrInputLegendPosition}, {True}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True, bNewLinkedChangeToDefaultState:=True, objNewDefaultState:="None")
        ucrChkLegend.AddParameterPresentCondition(True, "legend.position")
        ucrChkLegend.AddParameterPresentCondition(False, "legend.position", False)

        Dim dctLegendPosition As New Dictionary(Of String, String)
        ucrInputLegendPosition.SetParameter(New RParameter("legend.position", 6))
        dctLegendPosition.Add("None", Chr(34) & "none" & Chr(34))
        dctLegendPosition.Add("Left", Chr(34) & "left" & Chr(34))
        dctLegendPosition.Add("Right", Chr(34) & "right" & Chr(34))
        dctLegendPosition.Add("Top", Chr(34) & "top" & Chr(34))
        dctLegendPosition.Add("Bottom", Chr(34) & "bottom" & Chr(34))
        ucrInputLegendPosition.SetItems(dctLegendPosition)
        ucrInputLegendPosition.SetDropDownStyleAsNonEditable()

        ucrSaveGraph.SetPrefix("likert_graph")
        ucrSaveGraph.SetSaveTypeAsGraph()
        ucrSaveGraph.SetDataFrameSelector(ucrSelectorLikert.ucrAvailableDataFrames)
        ucrSaveGraph.SetAssignToIfUncheckedValue("last_graph")
        ucrSaveGraph.SetCheckBoxText("Store Graph")

        ucrSaveSummary.SetPrefix("likert_summary")
        ucrSaveSummary.SetSaveType(RObjectTypeLabel.Summary, strRObjectFormat:=RObjectFormat.Text)
        ucrSaveSummary.SetDataFrameSelector(ucrSelectorLikert.ucrAvailableDataFrames)
        ucrSaveSummary.SetAssignToIfUncheckedValue("last_summary")
        ucrSaveSummary.SetCheckBoxText("Store Summary")

        lblLevelWarning = New Label()
        lblLevelWarning.AutoSize = False
        lblLevelWarning.ForeColor = System.Drawing.Color.Red
        lblLevelWarning.Text = GetTranslation("All factors must have the same number of levels.")
        lblLevelWarning.Visible = False
        lblLevelWarning.Size = New System.Drawing.Size(160, 40)
        Controls.Add(lblLevelWarning)
        lblLevelWarning.BringToFront()
    End Sub

    Private Sub SetDefaults()
        clsPlotOperator = New ROperator
        clsPlotFunction = New RFunction
        clsThemeFunction = New RFunction
        clsSummaryFunction = New RFunction
        clsLikertSummaryFunction = New RFunction
        clsGetDataFrame = New RFunction
        clsGetGroupingFunction = New RFunction
        clsGridLibrary = New RFunction
        clsDetachGrid = New RFunction
        clsDevOff = New RFunction
        clsDummyFunction = New RFunction
        ucrBase.clsRsyntax.ClearCodes()

        pnlGraph.Visible = bShowingGraph
        pnlSummary.Visible = Not bShowingGraph
        rdoGraph.Checked = bShowingGraph
        rdoSummary.Checked = Not bShowingGraph

        clsDummyFunction.AddParameter("type", Chr(34) & "bar" & Chr(34), iPosition:=0)

        clsLikertSummaryFunction.SetPackageName("likert")
        clsLikertSummaryFunction.SetRCommand("likert")
        clsLikertSummaryFunction.SetAssignTo("likert_object")

        clsPlotFunction.SetRCommand("plot")
        clsPlotFunction.AddParameter("include.histogram", "FALSE", iPosition:=2)

        clsPlotOperator.SetOperation("+")
        clsPlotOperator.AddParameter("plot", clsRFunctionParameter:=clsPlotFunction, iPosition:=0)

        clsThemeFunction.SetPackageName("ggplot2")
        clsThemeFunction.SetRCommand("theme")

        clsSummaryFunction.SetRCommand("summary")

        clsGridLibrary.SetRCommand("library")
        clsGridLibrary.AddParameter("package", Chr(34) & "grid" & Chr(34), bIncludeArgumentName:=False)

        clsDetachGrid.SetRCommand("detach")
        clsDetachGrid.AddParameter("name", Chr(34) & "package:grid" & Chr(34), bIncludeArgumentName:=False)
        clsDetachGrid.AddParameter("character.only", "TRUE")
        clsDetachGrid.AddParameter("unload", "TRUE")
        clsDevOff.SetRCommand("dev.off")

        ucrSelectorLikert.Reset()
        ucrReceiverMultipleLikert.SetMeAsReceiver()
        ucrInputFacetLayout.SetName(strLayoutVertical)
        ucrInputFacetLayout.bUpdateRCodeFromControl = True

        ucrChkIncludeHistogram.Checked = False
        ucrChkCentre.Checked = False
        ucrChkWrap.Checked = False
        ucrSaveGraph.ucrChkSave.Checked = False
        ucrSaveSummary.ucrChkSave.Checked = False
        cmdLikertOptions.Enabled = False
        bHistogramChecked = False
        bCentreChecked = False
        bLevelsValid = True

        If bShowingGraph Then
            ucrBase.clsRsyntax.SetBaseROperator(clsPlotOperator)
        Else
            ucrBase.clsRsyntax.SetBaseRFunction(clsSummaryFunction)
        End If
    End Sub

    Private Sub SetRCodeForControls(bReset As Boolean)
        ucrChkIncludeHistogram.SetRCode(clsPlotFunction, bReset)
        ucrNudCentre.SetRCode(clsPlotFunction, bReset)
        ucrNudWrap.SetRCode(clsPlotFunction, bReset)
        ucrChkLegend.SetRCode(clsThemeFunction, bReset)
        ucrInputLegendPosition.SetRCode(clsThemeFunction, bReset)
        ucrSaveGraph.SetRCode(clsPlotOperator, bReset)
        ucrSaveSummary.SetRCode(clsSummaryFunction, bReset)
        ucrPnlGraphType.SetRCode(clsDummyFunction, bReset)
        AddRemoveGrouping()
        AddRemoveFacetLayout()
        AddRemoveLegend()
    End Sub

    Public Sub TestOKEnabled()
        UpdateLevelWarning()

        If bShowingGraph Then
            If ucrReceiverMultipleLikert.IsEmpty() OrElse Not ucrSaveGraph.IsComplete OrElse Not bLevelsValid Then
                ucrBase.OKEnabled(False)
            Else
                ucrBase.OKEnabled(True)
                grpLikertOptions.Enabled = Not ucrReceiverMultipleLikert.IsEmpty()
            End If
        Else
            If ucrReceiverMultipleLikert.IsEmpty() OrElse Not ucrSaveSummary.IsComplete OrElse Not bLevelsValid Then
                ucrBase.OKEnabled(False)
            Else
                ucrBase.OKEnabled(True)
            End If
        End If
    End Sub

    Private Sub ucrBase_ClickReset(sender As Object, e As EventArgs) Handles ucrBase.ClickReset
        ucrSaveGraph.Reset()
        ucrSaveSummary.Reset()
        SetDefaults()
        SetRCodeForControls(True)
        TestOKEnabled()
    End Sub

    Private Sub Controls_ControlContentsChanged(ucrChangedControl As ucrCore) Handles ucrReceiverMultipleLikert.ControlContentsChanged,
        ucrSaveGraph.ControlContentsChanged, ucrSaveSummary.ControlContentsChanged
        If ucrChangedControl Is ucrReceiverMultipleLikert Then
            bLevelsValid = SelectedVariablesHaveMatchingLevels()
        End If
        TestOKEnabled()
    End Sub

    Private Sub rdoGraph_CheckedChanged(sender As Object, e As EventArgs) Handles rdoGraph.CheckedChanged
        If rdoGraph.Checked Then
            bShowingGraph = True
            pnlGraph.Visible = True
            pnlSummary.Visible = False
            ucrBase.clsRsyntax.SetBaseROperator(clsPlotOperator)
            ManageGridLibrary()
            AddRemoveGrouping()
            AddRemoveFacetLayout()
            TestOKEnabled()
        End If
    End Sub

    Private Sub rdoSummary_CheckedChanged(sender As Object, e As EventArgs) Handles rdoSummary.CheckedChanged
        If rdoSummary.Checked Then
            bShowingGraph = False
            pnlGraph.Visible = False
            pnlSummary.Visible = True
            ucrBase.clsRsyntax.SetBaseRFunction(clsSummaryFunction)
            ucrBase.clsRsyntax.RemoveFromAfterCodes(clsDetachGrid)
            ucrBase.clsRsyntax.RemoveFromAfterCodes(clsDevOff)
            ucrBase.clsRsyntax.RemoveFromBeforeCodes(clsGridLibrary)
            AddRemoveGrouping()
            TestOKEnabled()
        End If
    End Sub

    Private Sub ucrChkIncludeHistogram_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrChkIncludeHistogram.ControlValueChanged
        If rdoBar.Checked Then
            bHistogramChecked = ucrChkIncludeHistogram.chkCheck.Checked
        End If
        ManageGridLibrary()
    End Sub

    Private Sub ucrChkCentre_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrChkCentre.ControlValueChanged
        If rdoBar.Checked Then
            bCentreChecked = ucrChkCentre.chkCheck.Checked
        End If
    End Sub

    Private Sub ucrPnlGraphType_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrPnlGraphType.ControlValueChanged
        If rdoBar.Checked Then
            clsDummyFunction.AddParameter("type", Chr(34) & "bar" & Chr(34), iPosition:=0)
            ucrChkIncludeHistogram.Enabled = True
            ucrChkCentre.Enabled = True
            ucrChkIncludeHistogram.chkCheck.Checked = bHistogramChecked
            ucrChkCentre.chkCheck.Checked = bCentreChecked
            clsPlotFunction.AddParameter("type", Chr(34) & "bar" & Chr(34), iPosition:=1)
            ucrNudCentre.Visible = bCentreChecked
        ElseIf rdoHeat.Checked Then
            clsDummyFunction.AddParameter("type", Chr(34) & "heat" & Chr(34), iPosition:=0)
            ucrChkIncludeHistogram.chkCheck.Checked = False
            ucrChkCentre.chkCheck.Checked = False
            ucrChkIncludeHistogram.Enabled = False
            ucrChkCentre.Enabled = False
            ucrNudCentre.Visible = False
            clsPlotFunction.AddParameter("type", Chr(34) & "heat" & Chr(34), iPosition:=1)
        ElseIf rdoDensity.Checked Then
            clsDummyFunction.AddParameter("type", Chr(34) & "density" & Chr(34), iPosition:=0)
            ucrChkIncludeHistogram.chkCheck.Checked = False
            ucrChkCentre.chkCheck.Checked = False
            ucrChkIncludeHistogram.Enabled = False
            ucrChkCentre.Enabled = False
            ucrNudCentre.Visible = False
            clsPlotFunction.AddParameter("type", Chr(34) & "density" & Chr(34), iPosition:=1)
        End If
        ManageGridLibrary()
        AddRemoveGrouping()
        AddRemoveFacetLayout()
        AddRemoveLegend()
    End Sub

    Private Sub ucrChkLegend_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrChkLegend.ControlValueChanged, ucrInputLegendPosition.ControlValueChanged
        AddRemoveLegend()
    End Sub

    Private Sub AddRemoveLegend()
        Dim clsLegendParameter As RParameter = clsThemeFunction.GetParameter("legend.position")

        If rdoBar.Checked Then
            clsPlotOperator.RemoveParameterByName("theme")
            If clsLegendParameter IsNot Nothing Then
                clsPlotFunction.AddParameter("legend.position", clsLegendParameter.strArgumentValue, iPosition:=6)
            Else
                clsPlotFunction.RemoveParameterByName("legend.position")
            End If
        Else
            clsPlotFunction.RemoveParameterByName("legend.position")
            If clsLegendParameter IsNot Nothing Then
                clsPlotOperator.AddParameter("theme", clsRFunctionParameter:=clsThemeFunction, iPosition:=1)
            Else
                clsPlotOperator.RemoveParameterByName("theme")
            End If
        End If
    End Sub

    Private Sub ucrReceiverMultipleLikert_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrReceiverMultipleLikert.ControlValueChanged
        If Not ucrReceiverMultipleLikert.IsEmpty Then
            clsGetDataFrame = GetDataFrameFunction(ucrSelectorLikert.strCurrentDataFrame, ucrReceiverMultipleLikert.GetVariableNames(), ucrReceiverMultipleLikert.Count())
            clsGetDataFrame.SetAssignTo("likert_data")
            clsLikertSummaryFunction.AddParameter("items", clsRFunctionParameter:=clsGetDataFrame, iPosition:=0, bIncludeArgumentName:=False)
            clsPlotFunction.AddParameter("x", clsRFunctionParameter:=clsLikertSummaryFunction, iPosition:=0, bIncludeArgumentName:=False)
            clsSummaryFunction.AddParameter("object", clsRFunctionParameter:=clsLikertSummaryFunction, iPosition:=0, bIncludeArgumentName:=False)
        Else
            clsLikertSummaryFunction.RemoveParameterByName("items")
            clsPlotFunction.RemoveParameterByName("x")
            clsSummaryFunction.RemoveParameterByName("object")
        End If
        grpLikertOptions.Enabled = Not ucrReceiverMultipleLikert.IsEmpty()
    End Sub

    Private Sub ucrReceiverFacetBy_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrReceiverFacetBy.ControlValueChanged, ucrInputFacetLayout.ControlValueChanged
        AddRemoveGrouping()
        AddRemoveFacetLayout()
    End Sub

    Private Sub AddRemoveGrouping()
        Dim bHeatGraph As Boolean = bShowingGraph AndAlso rdoHeat.Checked

        lblFacetBy.Enabled = Not bHeatGraph
        ucrReceiverFacetBy.Enabled = Not bHeatGraph
        If bHeatGraph AndAlso ucrSelectorLikert.CurrentReceiver Is ucrReceiverFacetBy Then
            ucrReceiverMultipleLikert.SetMeAsReceiver()
        End If

        If Not bHeatGraph AndAlso Not ucrReceiverFacetBy.IsEmpty() Then
            clsGetGroupingFunction = ucrReceiverFacetBy.GetVariables()
            clsGetGroupingFunction.SetAssignTo(ucrReceiverFacetBy.GetVariableNames(False))
            clsLikertSummaryFunction.AddParameter("grouping", clsRFunctionParameter:=clsGetGroupingFunction, iPosition:=1)
        Else
            clsLikertSummaryFunction.RemoveParameterByName("grouping")
        End If
    End Sub

    Private Sub AddRemoveFacetLayout()
        ucrInputFacetLayout.Enabled = clsLikertSummaryFunction.ContainsParameter("grouping") AndAlso rdoBar.Checked
        If ucrInputFacetLayout.Enabled Then
            Select Case ucrInputFacetLayout.GetText()
                Case strLayoutHorizontal
                    clsPlotFunction.AddParameter("panel.arrange", Chr(34) & "h" & Chr(34), iPosition:=5)
                Case strLayoutWrap
                    clsPlotFunction.AddParameter("panel.arrange", "NULL", iPosition:=5)
                Case Else
                    clsPlotFunction.AddParameter("panel.arrange", Chr(34) & "v" & Chr(34), iPosition:=5)
            End Select
        Else
            clsPlotFunction.RemoveParameterByName("panel.arrange")
        End If
    End Sub

    Private Sub ManageGridLibrary()
        If rdoBar.Checked AndAlso ucrChkIncludeHistogram.Checked Then
            ucrBase.clsRsyntax.AddToBeforeCodes(clsGridLibrary, iPosition:=0)
            ucrBase.clsRsyntax.AddToAfterCodes(clsDetachGrid, iPosition:=0)
            ucrBase.clsRsyntax.AddToAfterCodes(clsDevOff, iPosition:=1)
        Else
            ucrBase.clsRsyntax.RemoveFromBeforeCodes(clsGridLibrary)
            ucrBase.clsRsyntax.RemoveFromAfterCodes(clsDetachGrid)
            ucrBase.clsRsyntax.RemoveFromAfterCodes(clsDevOff)
        End If
    End Sub

    Private Sub UpdateLevelWarning()
        If lblLevelWarning IsNot Nothing Then
            lblLevelWarning.Visible = Not bLevelsValid AndAlso Not ucrReceiverMultipleLikert.IsEmpty()
            lblLevelWarning.Location = New System.Drawing.Point(
                ucrReceiverMultipleLikert.Left,
                ucrReceiverMultipleLikert.Bottom + 4)
        End If
    End Sub

    Private Function SelectedVariablesHaveMatchingLevels() As Boolean
        Dim varNames As List(Of String)
        Dim iExpectedLevels As Integer = -1
        Dim iLevels As Integer

        If ucrReceiverMultipleLikert.IsEmpty() Then Return True
        varNames = ucrReceiverMultipleLikert.GetVariableNamesAsList()
        If varNames.Count <= 1 Then Return True

        For Each strVar As String In varNames
            iLevels = GetVariableLevelCount(ucrSelectorLikert.strCurrentDataFrame, strVar)
            If iLevels < 0 Then Return False
            If iExpectedLevels = -1 Then
                iExpectedLevels = iLevels
            ElseIf iLevels <> iExpectedLevels Then
                Return False
            End If
        Next
        Return True
    End Function

    Private Function GetVariableLevelCount(strDataFrame As String, strVarName As String) As Integer
        Try
            Dim clsNlevels As New RFunction
            clsNlevels.SetRCommand("nlevels")
            Dim clsGetCol As New RFunction
            clsGetCol.SetRCommand(frmMain.clsRLink.strInstatDataObject & "$get_columns_from_data")
            clsGetCol.AddParameter("data_name", Chr(34) & strDataFrame & Chr(34))
            clsGetCol.AddParameter("col_names", Chr(34) & strVarName & Chr(34))
            clsNlevels.AddParameter("x", clsRFunctionParameter:=clsGetCol, bIncludeArgumentName:=False)
            Dim expResult As SymbolicExpression =
                frmMain.clsRLink.RunInternalScriptGetValue(clsNlevels.ToScript(), bSilent:=True)
            If expResult IsNot Nothing AndAlso
                expResult.Type <> Internals.SymbolicExpressionType.Null Then
                Return expResult.AsInteger()(0)
            End If
        Catch ex As Exception
            Debug.WriteLine("GetVariableLevelCount failed for " & strVarName & ": " & ex.Message)
        End Try
        Return -1
    End Function
End Class