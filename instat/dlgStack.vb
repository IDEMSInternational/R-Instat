' R- Instat
' Copyright (C) 2015-2017
'
' This program is free software: you can redistribute it and/or modify
' it under the terms of the GNU General Public License as published by
' the Free Software Foundation, either version 3 of the License, or
' (at your option) any later version.
'
' This program is distributed in the hope that it will be useful,
' but WITHOUT ANY WARRANTY; without even the implied warranty of
' MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
' GNU General Public License for more details.
'
' You should have received a copy of the GNU General Public License 
' along with this program.  If not, see <http://www.gnu.org/licenses/>.

Imports instat.dlgUnstack
Imports instat.Translations

Public Class dlgStack
    Public enumStackMode As String = StackMode.Prepare
    Public Enum StackMode
        Prepare
        Climatic
        Tricot
    End Enum

    Private Const strFetchedColumnsName As String = "colnames"
    Private clsUnnestTokensFunction As New RFunction
    Private clsPivotLongerFunction As New RFunction
    Private clsSelectFunction As New RFunction
    Private clsExpandFunction As New RFunction
    Private clsSelectIDFunction As New RFunction
    Private clsTypeConvertFunction As New RFunction
    Private clsSelectColumnsFunction As New RFunction
    Private clsGetVariablesFunction As New RFunction
    Private clsDummyFunction As New RFunction
    Private clsStackMultipleFunction As New RFunction
    Private clsFactorFunction As New RFunction
    Private clsMutateFunction As New RFunction
    Private clsRowNumberFunction As New RFunction
    Private clsMakePatternsFunction As New RFunction
    Private clsMutateFactorFunction As New RFunction
    Private clsMutateCorrectedFunction As New RFunction
    Private clsSelectExpandFunction As New RFunction
    Private clsPipeOperator As New ROperator
    Private clsStackOperator As New ROperator
    Private bFirstLoad As Boolean = True
    Private bReset As Boolean = True

    Private Sub dlgStack_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If bFirstLoad Then
            InitialiseDialog()
            bFirstLoad = False
        End If
        If bReset Then
            SetDefaults()
        End If
        SetRCodeForControls(bReset)
        SetHelpOptions()
        bReset = False
        TestOKEnabled()
        HideShowControls()
        autoTranslate(Me)
    End Sub

    Private Sub InitialiseDialog()
        ucrBase.iHelpTopicID = 57
        Dim dctToken As New Dictionary(Of String, String)
        Dim dctFormat As New Dictionary(Of String, String)
        Dim dctNamesSep As New Dictionary(Of String, String)

        ucrPnlStack.AddRadioButton(rdoUnnest)
        ucrPnlStack.AddRadioButton(rdoPivotLonger)
        ucrPnlStack.AddRadioButton(rdoExpand)
        ucrPnlStack.AddFunctionNamesCondition(rdoUnnest, "unnest_tokens")
        ucrPnlStack.AddFunctionNamesCondition(rdoPivotLonger, {"pivot_longer", "reshape"})
        ucrPnlStack.AddFunctionNamesCondition(rdoExpand, {"expand.dft", "type.convert"})

        ucrSelectorStack.SetParameter(New RParameter("tbl", 0))
        ucrSelectorStack.SetParameterIsrfunction()

        ucrReceiverColumnsToCarry.Selector = ucrSelectorStack
        ucrReceiverColumnsToCarry.SetParameterIsString()
        ucrReceiverColumnsToCarry.SetValuesToIgnore({"NULL"})

        ucrReceiverColumnsToBeStack.SetParameter(New RParameter("cols", 2))
        ucrReceiverColumnsToBeStack.Selector = ucrSelectorStack
        ucrReceiverColumnsToBeStack.SetParameterIsString()

        ucrReceiverExpand.SetParameter(New RParameter("col_name", 1))
        ucrReceiverExpand.Selector = ucrSelectorStack
        ucrReceiverExpand.SetParameterIsString()

        ucrReceiverFrequency.SetParameter(New RParameter("freq", 2))
        ucrReceiverFrequency.Selector = ucrSelectorStack
        ucrReceiverFrequency.SetParameterIsString()

        ucrReceiverSuccesses.bAutoFill = False

        ucrReceiverSuccesses.SetParameter(New RParameter("successes", 3))
        ucrReceiverSuccesses.Selector = ucrSelectorStack
        ucrReceiverSuccesses.SetParameterIsString()

        ucrNudSets.Minimum = 2
        ucrNudSets.SetText("2")

        ucrReceiverDropValues.SetParameter(New RParameter("drop", 4))
        ucrReceiverDropValues.Selector = ucrSelectorStack
        ucrReceiverDropValues.SetParameterIsString()
        ucrReceiverDropValues.SetLinkedDisplayControl(lblDropValues)
        ucrReceiverDropValues.bExcludeFromSelector = True

        ucrInputNamesTo.SetParameter(New RParameter("names_to", 3))
        ucrInputNamesTo.SetRDefault(Chr(34) & "names" & Chr(34))

        ucrChkDropMissingValues.SetParameter(New RParameter("values_drop_na", 5))
        ucrChkDropMissingValues.SetValuesCheckedAndUnchecked("TRUE", "FALSE")
        ucrChkDropMissingValues.SetRDefault("FALSE")
        ucrChkDropMissingValues.SetText("Drop Missing Values")

        ucrChkDropVariables.SetText("Drop Variables")
        ucrChkDropVariables.AddParameterValuesCondition(True, "drop", "True")
        ucrChkDropVariables.AddParameterValuesCondition(False, "drop", "False")
        ucrChkDropVariables.AddToLinkedControls(ucrReceiverDropValues, {True}, bNewLinkedHideIfParameterMissing:=True)

        ucrChkStackMultipleSets.SetText("Stack Multiple Column Sets")
        ucrChkStackMultipleSets.AddToLinkedControls(ucrFactorInto, {True}, bNewLinkedHideIfParameterMissing:=True)
        ucrChkStackMultipleSets.AddToLinkedControls(ucrChkDropVariables, {True}, bNewLinkedHideIfParameterMissing:=True)
        ucrChkStackMultipleSets.AddToLinkedControls(ucrPnlCarryColumns, {False}, bNewLinkedHideIfParameterMissing:=True)
        ucrChkStackMultipleSets.AddToLinkedControls(ucrInputValuesTo, {False}, bNewLinkedHideIfParameterMissing:=True)
        ucrChkStackMultipleSets.AddToLinkedControls(ucrChkDropMissingValues, {False}, bNewLinkedHideIfParameterMissing:=True)
        ucrChkStackMultipleSets.AddToLinkedControls(ucrChkDropPrefix, {False}, bNewLinkedHideIfParameterMissing:=True)
        ucrChkStackMultipleSets.AddToLinkedControls(ucrInputNamesTo, {False}, bNewLinkedHideIfParameterMissing:=True)
        ucrChkStackMultipleSets.AddFunctionNamesCondition(True, "reshape")
        ucrChkStackMultipleSets.AddFunctionNamesCondition(False, "pivot_longer")

        ucrInputNamesSep.SetParameter(New RParameter("names_sep", 1))
        dctNamesSep.Add("Period .", Chr(34) & "\\." & Chr(34))
        dctNamesSep.Add("Underscore _", Chr(34) & "_" & Chr(34))
        dctNamesSep.Add("Hyphen -", Chr(34) & "-" & Chr(34))
        ucrInputNamesSep.SetItems(dctNamesSep)
        ucrInputNamesSep.SetRDefault(Chr(34) & "\\." & Chr(34))

        ucrFactorInto.SetParameter(New RParameter("timevar", 3))
        ucrFactorInto.SetRDefault("variable")
        ucrFactorInto.SetLinkedDisplayControl(lblFactorInto)

        ucrPnlCarryColumns.AddRadioButton(rdoCarryAllColumns)
        ucrPnlCarryColumns.AddRadioButton(rdoCarryColumns)
        ucrPnlCarryColumns.AddParameterValuesCondition(rdoCarryAllColumns, "checked", "all_columns")
        ucrPnlCarryColumns.AddParameterValuesCondition(rdoCarryColumns, "checked", "columns")

        ucrPnlMultipleStack.AddRadioButton(rdoSeperatedBy)
        ucrPnlMultipleStack.AddRadioButton(rdoNSets)
        ucrPnlMultipleStack.AddParameterValuesCondition(rdoSeperatedBy, "check", "separate")
        ucrPnlMultipleStack.AddParameterValuesCondition(rdoNSets, "check", "sets")

        ucrInputValuesTo.SetParameter(New RParameter(" values_to", 4))
        ucrInputValuesTo.SetRDefault(Chr(34) & "value" & Chr(34))

        ucrInputToken.SetParameter(New RParameter("token", 3))
        dctToken.Add("Words", Chr(34) & "words" & Chr(34))
        dctToken.Add("Characters", Chr(34) & " characters" & (34))
        dctToken.Add("Character shingles", Chr(34) & "character_shingles" & Chr(34))
        dctToken.Add("Ngrams", Chr(34) & "ngrams" & Chr(34))
        dctToken.Add("Skip ngrams", Chr(34) & "skip_ngrams" & Chr(34))
        dctToken.Add("Sentences", Chr(34) & "sentences" & Chr(34))
        dctToken.Add("Lines", Chr(34) & "lines" & Chr(34))
        dctToken.Add("Paragraphs", Chr(34) & "paragraphs" & Chr(34))
        dctToken.Add("Regex", Chr(34) & "regex" & Chr(34))
        dctToken.Add("Tweets", Chr(34) & "tweets" & Chr(34))
        dctToken.Add("Penn treebank", Chr(34) & "ptb" & Chr(34))
        ucrInputToken.SetItems(dctToken)
        ucrInputToken.SetRDefault(Chr(34) & "words" & Chr(34))

        ucrInputFormat.SetParameter(New RParameter("format", 4))

        dctFormat.Add("Text", Chr(34) & "text" & Chr(34))
        dctFormat.Add("Man", Chr(34) & "man" & Chr(34))
        dctFormat.Add("Latex", Chr(34) & "latex" & Chr(34))
        dctFormat.Add("Html", Chr(34) & "html" & Chr(34))
        dctFormat.Add("Xml", Chr(34) & "xml" & Chr(34))
        ucrInputFormat.SetItems(dctFormat)
        ucrInputFormat.SetRDefault(Chr(34) & "text" & Chr(34))
        ucrInputFormat.bAllowNonConditionValues = False

        ucrInputOutput.SetParameter(New RParameter("output", 1))
        ucrInputOutput.SetRDefault("word")

        ucrChkPunctuation.SetParameter(New RParameter("strip_punct", 6))
        ucrChkPunctuation.SetValuesCheckedAndUnchecked("FALSE", "TRUE")
        ucrChkPunctuation.SetRDefault("TRUE")
        ucrChkPunctuation.SetText("Punctuation")

        ucrChkUrl.SetParameter(New RParameter("strip_url", 9))
        ucrChkUrl.SetValuesCheckedAndUnchecked("FALSE", "TRUE")
        ucrChkUrl.SetRDefault("TRUE")
        ucrChkUrl.SetText("URL")

        ucrChkToLowerCase.SetText("To Lower Case")
        ucrChkToLowerCase.SetParameter(New RParameter("to_lower ", 5))
        ucrChkToLowerCase.SetValuesCheckedAndUnchecked("FALSE", "TRUE")
        ucrChkToLowerCase.SetRDefault("TRUE")

        ucrInputPattern.SetParameter(New RParameter("pattern", 5))

        ucrReceiverTextColumn.SetParameter(New RParameter("input", 0))
        ucrReceiverTextColumn.SetParameterIsRFunction()
        ucrReceiverTextColumn.Selector = ucrSelectorStack
        ucrReceiverTextColumn.strSelectorHeading = "Characters"
        ucrReceiverTextColumn.SetDataType("character")

        ucrChkDropPrefix.SetText("Drop Prefix:")
        ucrChkDropPrefix.AddParameterPresentCondition(True, "names_prefix")
        ucrChkDropPrefix.AddParameterPresentCondition(False, "names_prefix", False)

        ucrInputDropPrefix.SetParameter(New RParameter("names_prefix", 6))
        ucrInputDropPrefix.SetValuesToIgnore({"NULL"})

        ucrInputToken.AddToLinkedControls(ucrInputPattern, {"Regex"}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True)
        ucrInputToken.AddToLinkedControls(ucrChkPunctuation, {"Words", "Tweets"}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True)
        ucrInputToken.AddToLinkedControls(ucrChkUrl, {"Tweets"}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True)
        ucrPnlStack.AddToLinkedControls(ucrPnlCarryColumns, {rdoPivotLonger}, bNewLinkedHideIfParameterMissing:=True)
        ucrPnlStack.AddToLinkedControls({ucrReceiverTextColumn, ucrInputOutput, ucrInputToken, ucrInputFormat, ucrChkToLowerCase}, {rdoUnnest}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True)
        ucrPnlStack.AddToLinkedControls({ucrInputNamesTo, ucrChkDropMissingValues, ucrFactorInto, ucrInputValuesTo, ucrChkStackMultipleSets, ucrReceiverColumnsToBeStack}, {rdoPivotLonger}, bNewLinkedHideIfParameterMissing:=True, bNewLinkedAddRemoveParameter:=True)
        ucrChkDropPrefix.AddToLinkedControls(ucrInputDropPrefix, {True}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True)
        ucrPnlStack.AddToLinkedControls(ucrChkDropPrefix, {rdoPivotLonger}, bNewLinkedHideIfParameterMissing:=True, bNewLinkedChangeToDefaultState:=True, objNewDefaultState:=False)
        ucrPnlStack.AddToLinkedControls({ucrReceiverExpand, ucrReceiverFrequency, ucrReceiverSuccesses}, {rdoExpand}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True)
        ucrPnlMultipleStack.AddToLinkedControls({ucrInputNamesSep}, {rdoSeperatedBy}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True)
        ucrPnlMultipleStack.AddToLinkedControls({ucrNudSets}, {rdoNSets}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True)

        ucrReceiverTextColumn.SetLinkedDisplayControl(lblVariable)
        ucrReceiverColumnsToBeStack.SetLinkedDisplayControl(lblColumnsTostack)
        ucrInputNamesTo.SetLinkedDisplayControl(lblNamesTo)
        ucrReceiverSuccesses.SetLinkedDisplayControl(lblSuccessesVar)
        ucrInputValuesTo.SetLinkedDisplayControl(lblValuesTo)
        ucrInputToken.SetLinkedDisplayControl(lblToken)
        ucrInputFormat.SetLinkedDisplayControl(lblFormat)
        ucrInputOutput.SetLinkedDisplayControl(lblOutput)
        ucrInputPattern.SetLinkedDisplayControl(lblPattern)
        ucrReceiverExpand.SetLinkedDisplayControl(lblExpandFactor)
        ucrReceiverFrequency.SetLinkedDisplayControl(lblFrequencyVar)

        ttPattern.SetToolTip(ucrInputPattern.txtInput, " ""Chapter [\d]"" for regex token or "" "" ")

        ucrSaveNewDataName.SetSaveTypeAsDataFrame()
        ucrSaveNewDataName.SetDataFrameSelector(ucrSelectorStack.ucrAvailableDataFrames)
        ucrSaveNewDataName.SetLabelText("New Data Frame Name:")
        ucrSaveNewDataName.SetIsTextBox()
    End Sub

    Private Sub SetDefaults()
        clsPivotLongerFunction = New RFunction
        clsUnnestTokensFunction = New RFunction
        clsSelectFunction = New RFunction
        clsExpandFunction = New RFunction
        clsTypeConvertFunction = New RFunction
        clsSelectColumnsFunction = New RFunction
        clsGetVariablesFunction = New RFunction
        clsDummyFunction = New RFunction
        clsStackMultipleFunction = New RFunction
        clsMutateFunction = New RFunction
        clsRowNumberFunction = New RFunction
        clsMakePatternsFunction = New RFunction
        clsSelectIDFunction = New RFunction
        clsMutateFactorFunction = New RFunction
        clsFactorFunction = New RFunction
        clsPipeOperator = New ROperator
        clsStackOperator = New ROperator
        clsMutateCorrectedFunction = New RFunction
        clsSelectExpandFunction = New RFunction

        ucrSelectorStack.Reset()
        ucrSaveNewDataName.Reset()
        rdoCarryAllColumns.Checked = True
        ucrReceiverColumnsToBeStack.SetMeAsReceiver()

        clsDummyFunction.AddParameter("drop", "False", iPosition:=0)
        clsDummyFunction.AddParameter("checked", "all_columns", iPosition:=1)
        clsDummyFunction.AddParameter("check", "separate", iPosition:=2)


        clsPivotLongerFunction.SetRCommand("pivot_longer")
        clsPivotLongerFunction.SetPackageName("tidyr")

        clsUnnestTokensFunction.SetPackageName("tidytext")
        clsUnnestTokensFunction.SetRCommand("unnest_tokens")

        clsSelectFunction.SetRCommand("select")
        clsSelectFunction.SetPackageName("dplyr")

        clsSelectColumnsFunction.SetPackageName("dplyr")
        clsSelectColumnsFunction.SetRCommand("select")

        clsMutateFunction.SetPackageName("dplyr")
        clsMutateFunction.SetRCommand("mutate")
        clsMutateFunction.AddParameter("id", clsRFunctionParameter:=clsRowNumberFunction, iPosition:=0)

        clsSelectIDFunction.SetPackageName("dplyr")
        clsSelectIDFunction.SetRCommand("select")
        clsSelectIDFunction.AddParameter("id_var", "id", iPosition:=0, bIncludeArgumentName:=False)
        clsSelectIDFunction.AddParameter("every_var", "everything()", iPosition:=1, bIncludeArgumentName:=False)

        clsRowNumberFunction.SetPackageName("dplyr")
        clsRowNumberFunction.SetRCommand("row_number")

        clsFactorFunction.SetRCommand("factor")

        clsMutateFactorFunction.SetPackageName("dplyr")
        clsMutateFactorFunction.SetRCommand("mutate")

        clsStackMultipleFunction.SetPackageName("tidyr")
        clsStackMultipleFunction.SetRCommand("pivot_longer")
        clsStackMultipleFunction.AddParameter("names_sep", Chr(34) & "\\." & Chr(34), iPosition:=1)

        clsMakePatternsFunction.SetPackageName("instatExtras")
        clsMakePatternsFunction.SetRCommand("make_names_pattern")
        clsMakePatternsFunction.AddParameter("num", "2", bIncludeArgumentName:=False, iPosition:=1)

        clsGetVariablesFunction.SetRCommand(frmMain.clsRLink.strInstatDataObject & "$get_columns_from_data")
        clsGetVariablesFunction.SetAssignTo(strFetchedColumnsName)

        clsExpandFunction.SetPackageName("vcdExtra")
        clsExpandFunction.SetRCommand("expand.dft")
        clsExpandFunction.AddParameter("x", clsRFunctionParameter:=clsGetVariablesFunction, iPosition:=0)

        clsTypeConvertFunction.SetRCommand("type.convert")
        clsTypeConvertFunction.AddParameter("x", clsRFunctionParameter:=clsExpandFunction, iPosition:=0)
        clsTypeConvertFunction.AddParameter("as.is", "FALSE", iPosition:=1)

        clsMutateCorrectedFunction.SetPackageName("dplyr")
        clsMutateCorrectedFunction.SetRCommand("mutate")

        clsSelectExpandFunction.SetPackageName("dplyr")
        clsSelectExpandFunction.SetRCommand("select")

        clsPipeOperator.SetOperation(" %>% ")
        clsPipeOperator.AddParameter("left", clsRFunctionParameter:=ucrSelectorStack.ucrAvailableDataFrames.clsCurrDataFrame, iPosition:=0)
        clsPipeOperator.AddParameter("right", clsRFunctionParameter:=clsSelectFunction, iPosition:=1)

        clsStackOperator.SetOperation("%>%")
        clsStackOperator.AddParameter("right2", clsRFunctionParameter:=clsMutateFunction, iPosition:=2)
        clsStackOperator.AddParameter("right4", clsRFunctionParameter:=clsStackMultipleFunction, iPosition:=4)
        clsStackOperator.SetAssignTo(ucrSelectorStack.ucrAvailableDataFrames.cboAvailableDataFrames.Text & "_stacked", strTempDataframe:=ucrSelectorStack.ucrAvailableDataFrames.cboAvailableDataFrames.Text & "_stacked")
        AddStackNamesParmeter()
        AddFactorVarParameter()
        ucrBase.clsRsyntax.SetBaseRFunction(clsPivotLongerFunction)
    End Sub

    Private Sub SetRCodeForControls(bReset As Boolean)
        ucrReceiverColumnsToBeStack.AddAdditionalCodeParameterPair(clsStackMultipleFunction, New RParameter("cols", 0), iAdditionalPairNo:=1)
        ucrSelectorStack.AddAdditionalCodeParameterPair(clsStackOperator, New RParameter("data", ucrSelectorStack.ucrAvailableDataFrames.clsCurrDataFrame, 0), iAdditionalPairNo:=1)

        ucrSaveNewDataName.AddAdditionalRCode(clsUnnestTokensFunction, iAdditionalPairNo:=1)
        ucrSaveNewDataName.AddAdditionalRCode(clsTypeConvertFunction, iAdditionalPairNo:=2)


        ucrReceiverTextColumn.SetRCode(clsUnnestTokensFunction, bReset)
        ucrSelectorStack.SetRCode(clsUnnestTokensFunction, bReset)
        ucrSaveNewDataName.SetRCode(clsPivotLongerFunction, bReset)
        ucrInputToken.SetRCode(clsUnnestTokensFunction, bReset)
        ucrInputFormat.SetRCode(clsUnnestTokensFunction, bReset)
        ucrChkToLowerCase.SetRCode(clsUnnestTokensFunction, bReset)
        ucrInputPattern.SetRCode(clsUnnestTokensFunction, bReset)
        ucrChkPunctuation.SetRCode(clsUnnestTokensFunction, bReset)
        ucrChkUrl.SetRCode(clsUnnestTokensFunction, bReset)
        ucrInputOutput.SetRCode(clsUnnestTokensFunction, bReset)
        ucrInputNamesTo.SetRCode(clsPivotLongerFunction, bReset)
        ucrChkDropMissingValues.SetRCode(clsPivotLongerFunction, bReset)
        ucrInputValuesTo.SetRCode(clsPivotLongerFunction, bReset)
        ucrPnlStack.SetRCode(ucrBase.clsRsyntax.clsBaseFunction, bReset)
        ucrInputDropPrefix.SetRCode(clsPivotLongerFunction, bReset)
        ucrChkDropPrefix.SetRCode(clsPivotLongerFunction, bReset)
        ucrInputNamesSep.SetRCode(clsStackMultipleFunction, bReset)
        ucrReceiverFrequency.SetRCode(clsExpandFunction, bReset)
        If bReset Then
            ucrChkStackMultipleSets.SetRCode(ucrBase.clsRsyntax.clsBaseFunction, bReset)
            ucrChkDropVariables.SetRCode(clsDummyFunction, bReset)
            ucrReceiverColumnsToBeStack.SetRCode(clsPivotLongerFunction, bReset)
            ucrPnlCarryColumns.SetRCode(clsDummyFunction, bReset)
            ucrPnlMultipleStack.SetRCode(clsDummyFunction, bReset)
        End If
    End Sub

    Private Sub TestOKEnabled()
        If rdoUnnest.Checked Then
            If ucrReceiverTextColumn.IsEmpty OrElse ucrInputOutput.IsEmpty OrElse
                ucrInputToken.IsEmpty OrElse
                ucrInputFormat.IsEmpty OrElse Not ucrSaveNewDataName.IsComplete Then
                ucrBase.OKEnabled(False)
            Else
                ucrBase.OKEnabled(True)
            End If
        ElseIf rdoPivotLonger.Checked Then
            If ucrReceiverColumnsToBeStack.IsEmpty OrElse Not ucrSaveNewDataName.IsComplete OrElse
                ucrInputNamesTo.IsEmpty OrElse ucrInputValuesTo.IsEmpty OrElse
                ucrFactorInto.IsEmpty OrElse
                (ucrReceiverColumnsToCarry.IsEmpty AndAlso rdoCarryColumns.Checked) Then
                ucrBase.OKEnabled(False)
            Else
                ucrBase.OKEnabled(True)
            End If
            If ucrChkStackMultipleSets.Checked Then
                If ucrChkDropVariables.Checked AndAlso ucrReceiverDropValues.IsEmpty Then
                    ucrBase.OKEnabled(False)
                Else
                    ucrBase.OKEnabled(True)
                End If
            End If
        Else
            ucrBase.OKEnabled(Not ucrReceiverExpand.IsEmpty _
                              AndAlso Not ucrReceiverFrequency.IsEmpty _
                              AndAlso ucrSaveNewDataName.IsComplete)
        End If
    End Sub

    Private Sub ucrBase_ClickReset(sender As Object, e As EventArgs) Handles ucrBase.ClickReset
        SetDefaults()
        SetRCodeForControls(True)
        TestOKEnabled()
    End Sub

    Private Sub ucrSelectorStack_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrSelectorStack.ControlValueChanged
        clsPipeOperator.AddParameter("left", clsRFunctionParameter:=ucrSelectorStack.ucrAvailableDataFrames.clsCurrDataFrame, iPosition:=0)
        SetDataFramePrefix()
    End Sub

    Private Sub SetDataFramePrefix()
        Dim strDataframeName As String = ucrSelectorStack.ucrAvailableDataFrames.cboAvailableDataFrames.Text
        If strDataframeName = "" OrElse ucrSaveNewDataName.bUserTyped Then
            Exit Sub
        End If

        If rdoPivotLonger.Checked Then
            ucrSaveNewDataName.SetPrefix(strDataframeName & "_stacked")
        ElseIf rdoUnnest.Checked Then
            ucrSaveNewDataName.SetPrefix(strDataframeName & "__unnest")
        Else
            ucrSaveNewDataName.SetPrefix(strDataframeName & "__expand")
        End If
    End Sub

    Private Sub ucrPnlStack_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrPnlStack.ControlValueChanged
        SetDataFramePrefix()
        If rdoUnnest.Checked Then
            ucrReceiverTextColumn.SetMeAsReceiver()
            ucrBase.clsRsyntax.SetBaseRFunction(clsUnnestTokensFunction)
        ElseIf rdoPivotLonger.Checked Then
            ucrBase.clsRsyntax.SetBaseRFunction(clsPivotLongerFunction)
        Else
            ucrBase.clsRsyntax.SetBaseRFunction(clsTypeConvertFunction)
            ucrReceiverExpand.SetMeAsReceiver()
        End If
        AddStackNamesParmeter()
        AddFactorVarParameter()
        HideShowControls()
    End Sub

    Private Sub CarryColumns_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrPnlCarryColumns.ControlValueChanged,
    ucrReceiverColumnsToBeStack.ControlValueChanged, ucrReceiverColumnsToCarry.ControlValueChanged
        Excludevariables()

        If rdoCarryColumns.Checked Then
            ucrReceiverColumnsToCarry.Visible = True
            ucrReceiverColumnsToCarry.SetMeAsReceiver()
        Else
            ucrReceiverColumnsToCarry.Visible = False
            ucrReceiverColumnsToBeStack.SetMeAsReceiver()
        End If

        clsSelectFunction.ClearParameters()

        Dim iPosition As Integer = 0
        For Each strColumn In ucrReceiverColumnsToBeStack.GetVariableNamesAsList
            clsSelectFunction.AddParameter(strColumn, strColumn, iPosition:=iPosition, bIncludeArgumentName:=False)
            iPosition = iPosition + 1
        Next

        If rdoCarryColumns.Checked Then
            For Each strColumn In ucrReceiverColumnsToCarry.GetVariableNamesAsList
                If Not ucrReceiverColumnsToBeStack.GetVariableNamesAsList.Contains(strColumn) Then
                    clsSelectFunction.AddParameter(strColumn, strColumn, iPosition:=iPosition, bIncludeArgumentName:=False)
                    iPosition = iPosition + 1
                End If
            Next

        End If
        Dim lstControlVars As List(Of String) = ucrReceiverColumnsToBeStack.GetVariableNamesAsList()

        Dim strControlVar As String = "c(" &
    String.Join(", ", lstControlVars.Select(Function(x) Chr(34) & x & Chr(34))) &
    ")"

        clsMakePatternsFunction.AddParameter("items", strControlVar, iPosition:=0)

        AddRemoveDataOrPipeOperator()
    End Sub

    Private Sub AddRemoveDataOrPipeOperator()
        clsPivotLongerFunction.RemoveParameterByName(If(rdoCarryAllColumns.Checked _
                                                   , "%>%", "data"))
        If rdoCarryAllColumns.Checked Then
            clsPivotLongerFunction.AddParameter("data", clsRFunctionParameter:=ucrSelectorStack.ucrAvailableDataFrames.clsCurrDataFrame, iPosition:=0)
        Else
            clsPivotLongerFunction.AddParameter("%>%", clsROperatorParameter:=clsPipeOperator, iPosition:=0, bIncludeArgumentName:=False)
        End If
    End Sub

    Private Sub CoreControls_ControlContentesChanged(ucrChangedControl As ucrCore) Handles ucrReceiverColumnsToBeStack.ControlContentsChanged,
        ucrInputNamesTo.ControlContentsChanged, ucrInputValuesTo.ControlContentsChanged, ucrSaveNewDataName.ControlContentsChanged,
        ucrInputOutput.ControlContentsChanged, ucrReceiverTextColumn.ControlContentsChanged, ucrInputToken.ControlContentsChanged,
        ucrInputDropPrefix.ControlContentsChanged, ucrFactorInto.ControlContentsChanged, ucrPnlStack.ControlContentsChanged,
        ucrInputFormat.ControlContentsChanged, ucrInputPattern.ControlContentsChanged,
        ucrReceiverColumnsToCarry.ControlContentsChanged, ucrChkDropMissingValues.ControlContentsChanged, ucrChkDropPrefix.ControlContentsChanged,
        ucrChkStackMultipleSets.ControlContentsChanged, ucrReceiverFrequency.ControlContentsChanged, ucrReceiverExpand.ControlContentsChanged,
        ucrChkDropVariables.ControlContentsChanged, ucrReceiverDropValues.ControlContentsChanged
        TestOKEnabled()
    End Sub

    Private Sub ucrChkStackMultipleSets_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrChkStackMultipleSets.ControlValueChanged, ucrChkDropVariables.ControlValueChanged

        If ucrChkStackMultipleSets.Checked Then
            ucrBase.clsRsyntax.SetBaseROperator(clsStackOperator)
            ucrReceiverColumnsToBeStack.SetMeAsReceiver()
            If ucrChkDropVariables.Checked Then
                ucrReceiverDropValues.SetMeAsReceiver()
            End If
        Else
            ucrBase.clsRsyntax.SetBaseRFunction(clsPivotLongerFunction)
            If ucrChkDropVariables.Checked Then
                ucrReceiverColumnsToBeStack.SetMeAsReceiver()
            End If
        End If
        AddStackNamesParmeter()
        AddFactorVarParameter()
        TestOKEnabled()
        HideShowControls()
    End Sub

    Private Sub HideShowControls()
        If ucrChkStackMultipleSets.Checked Then
            ucrChkDropPrefix.Visible = False
            ucrInputDropPrefix.Visible = False
        Else
            ucrChkDropPrefix.Visible = True
            If ucrChkDropPrefix.Checked Then
                ucrInputDropPrefix.Visible = True
            Else
                ucrInputDropPrefix.Visible = False
            End If
        End If
        grpStackColSets.Visible = rdoPivotLonger.Checked AndAlso ucrChkStackMultipleSets.Checked
    End Sub

    Private Function GetFetchedColumnReference(strColumn As String) As String
        Return strFetchedColumnsName & "[[" & Chr(34) & strColumn & Chr(34) & "]]"
    End Function

    Private Sub ucrReceiverExpand_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrReceiverExpand.ControlValueChanged, ucrReceiverFrequency.ControlValueChanged, ucrReceiverSuccesses.ControlValueChanged, ucrSelectorStack.ControlValueChanged
        If ucrReceiverExpand.lstSelectedVariables.Items.Count <= 0 Then
            Exit Sub
        End If

        Dim lstVariables As List(Of String) = ucrReceiverExpand.GetVariableNamesAsList()
        Dim lstFetch As New List(Of String)(lstVariables)   ' columns fetched into the fetched-columns object
        Dim lstExpand As New List(Of String)(lstVariables)  ' and here columns passed to expand.dft
        Dim strVarFrequency As String = ucrReceiverFrequency.GetVariableNames(False)
        Dim strSuccesses As String = ucrReceiverSuccesses.GetVariableNames(False)
        Dim bHasSuccesses As Boolean = Not ucrReceiverSuccesses.IsEmpty AndAlso Not ucrReceiverFrequency.IsEmpty

        If Not ucrReceiverFrequency.IsEmpty AndAlso Not lstVariables.Contains(strVarFrequency) Then
            lstFetch.Add(strVarFrequency)
            lstExpand.Add(strVarFrequency)
        End If
        If bHasSuccesses AndAlso Not lstFetch.Contains(strSuccesses) Then
            lstFetch.Add(strSuccesses)
        End If

        clsGetVariablesFunction.AddParameter("data_name", Chr(34) & ucrSelectorStack.ucrAvailableDataFrames.strCurrDataFrame & Chr(34), iPosition:=0)
        clsGetVariablesFunction.AddParameter("col_names", frmMain.clsRLink.GetListAsRString(lstFetch, bWithQuotes:=True), iPosition:=1)

        If bHasSuccesses Then
            Dim strTotal As String = GetFetchedColumnReference(strVarFrequency)
            Dim strSucc As String = GetFetchedColumnReference(strSuccesses)

            ' select only the chosen variables from the fetched columns, keeping clsGetVariablesFunction in the script tree            clsSelectExpandFunction.ClearParameters()
            clsSelectExpandFunction.AddParameter(".data", clsRFunctionParameter:=clsGetVariablesFunction, iPosition:=0, bIncludeArgumentName:=False)
            clsSelectExpandFunction.AddParameter("cols", "dplyr::all_of(" & frmMain.clsRLink.GetListAsRString(lstExpand, bWithQuotes:=True) & ")", iPosition:=1, bIncludeArgumentName:=False)
            clsExpandFunction.AddParameter("x", clsRFunctionParameter:=clsSelectExpandFunction, iPosition:=0)

            clsMutateCorrectedFunction.ClearParameters()
            clsMutateCorrectedFunction.AddParameter("data", clsRFunctionParameter:=clsExpandFunction, iPosition:=0, bIncludeArgumentName:=False)
            clsMutateCorrectedFunction.AddParameter(Chr(34) & strSuccesses & "_corrected" & Chr(34),
                                                    "as.integer(sequence(" & strTotal & ") <= rep(" & strSucc & ", " & strTotal & "))", iPosition:=1)
            clsTypeConvertFunction.AddParameter("x", clsRFunctionParameter:=clsMutateCorrectedFunction, iPosition:=0)
        Else
            clsExpandFunction.AddParameter("x", clsRFunctionParameter:=clsGetVariablesFunction, iPosition:=0)
            clsTypeConvertFunction.AddParameter("x", clsRFunctionParameter:=clsExpandFunction, iPosition:=0)
        End If
    End Sub

    Private Sub ucrSelectorStack_DataFrameChanged() Handles ucrSelectorStack.ControlContentsChanged
        If rdoExpand.Checked Then
            ucrReceiverExpand.SetMeAsReceiver()
        End If
    End Sub

    Private Sub ucrChkDropVariables_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrChkDropVariables.ControlValueChanged
        If ucrChkDropVariables.Checked Then
            clsDummyFunction.AddParameter("drop", "True", iPosition:=0)
        Else
            clsDummyFunction.AddParameter("drop", "False", iPosition:=0)
        End If
        Excludevariables()
    End Sub

    Private Sub SetHelpOptions()
        Select Case enumStackMode
            Case StackMode.Prepare
                ucrBase.iHelpTopicID = 57
            Case StackMode.Climatic
                ucrBase.iHelpTopicID = 607
            Case UnstackMode.Tricot
                ucrBase.iHelpTopicID = 750
        End Select
    End Sub

    Private Sub Excludevariables()
        If ucrChkDropVariables.Checked Then
            ucrReceiverDropValues.SetMeAsReceiver()
            ucrReceiverColumnsToBeStack.bExcludeFromSelector = True
        Else
            ucrReceiverColumnsToBeStack.bExcludeFromSelector = False
            ucrReceiverColumnsToBeStack.SetMeAsReceiver()
        End If
    End Sub

    Private Sub ucrReceiverDropValues_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrReceiverDropValues.ControlValueChanged
        Excludevariables()
        Dim lstDropVars As List(Of String) = ucrReceiverDropValues.GetVariableNamesAsList()

        If lstDropVars.Count > 0 Then
            clsSelectColumnsFunction.AddParameter(
                ".cols",
                "-" & frmMain.clsRLink.GetListAsRString(lstDropVars, bWithQuotes:=True),
                bIncludeArgumentName:=False
            )
            clsStackOperator.AddParameter("right1", clsRFunctionParameter:=clsSelectColumnsFunction, iPosition:=1)
        Else
            clsSelectColumnsFunction.RemoveParameterByName(".cols")
            clsStackOperator.RemoveParameterByName("right1")
        End If
    End Sub

    Private Sub ucrChkDropPrefix_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrChkDropPrefix.ControlValueChanged, ucrInputDropPrefix.ControlValueChanged
        HideShowControls()
    End Sub

    Private Sub ucrFactorInto_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrFactorInto.ControlValueChanged
        SetNamesToParameter()
        AddFactorVarParameter()
    End Sub

    Private Sub AddFactorVarParameter()
        Dim strFactorName As String = ucrFactorInto.GetText()

        If ucrChkStackMultipleSets.Checked Then
            If Not ucrFactorInto.IsEmpty Then
                clsMutateFactorFunction.AddParameter("variable", clsRFunctionParameter:=clsFactorFunction, iPosition:=0)
                clsFactorFunction.AddParameter("var", strFactorName, bIncludeArgumentName:=False, iPosition:=0)
                clsStackOperator.AddParameter("right5", clsRFunctionParameter:=clsMutateFactorFunction, iPosition:=5)
            Else
                clsMutateFactorFunction.RemoveParameterByName("variable")
                clsFactorFunction.RemoveParameterByName("var")
                clsStackOperator.RemoveParameterByName("right5")
            End If
        Else
            clsStackOperator.RemoveParameterByName("right5")
            clsMutateFactorFunction.RemoveParameterByName("variable")
            clsFactorFunction.RemoveParameterByName("var")
        End If
    End Sub

    Private Sub SetNamesToParameter()
        Dim strFactorName As String = ucrFactorInto.GetText()

        If strFactorName = "" Then
            clsStackMultipleFunction.RemoveParameterByName("names_to")
            Exit Sub
        End If

        Dim strNamesTo As String

        If rdoSeperatedBy.Checked Then
            ' factor first, .value second
            strNamesTo = "c(" & Chr(34) & strFactorName & Chr(34) & ", " &
                           Chr(34) & ".value" & Chr(34) & ")"
        Else
            ' .value first, factor second
            strNamesTo = "c(" & Chr(34) & ".value" & Chr(34) & ", " &
                           Chr(34) & strFactorName & Chr(34) & ")"
        End If

        clsStackMultipleFunction.AddParameter("names_to", strNamesTo, iPosition:=3)
    End Sub

    Private Sub AddStackNamesParmeter()
        ' Remove both parameters first
        clsStackMultipleFunction.RemoveParameterByName("names_pattern")
        clsStackMultipleFunction.RemoveParameterByName("names_sep")


        If rdoSeperatedBy.Checked Then
            clsStackOperator.AddParameter("right3", clsRFunctionParameter:=clsSelectIDFunction, iPosition:=3)
            clsStackMultipleFunction.AddParameter("names_sep",
                                            Chr(34) & "\\." & Chr(34),
                                            iPosition:=1)
        Else
            clsStackMultipleFunction.AddParameter("names_pattern", clsRFunctionParameter:=clsMakePatternsFunction, iPosition:=1)
            clsStackOperator.RemoveParameterByName("right3")

        End If
    End Sub

    Private Sub ucrPnlMultipleStack_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrPnlMultipleStack.ControlValueChanged
        AddStackNamesParmeter()
        SetNamesToParameter()
    End Sub

    Private Sub ucrNudSets_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrNudSets.ControlValueChanged
        clsMakePatternsFunction.AddParameter("num", ucrNudSets.GetText, bIncludeArgumentName:=False, iPosition:=1)
    End Sub

End Class