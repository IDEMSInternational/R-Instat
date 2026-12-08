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

Imports instat.Translations
Imports RDotNet

Public Class dlgBarAndPieChart
    Private bResetLineLayerSubdialog As Boolean = True
    Private clsRggplotFunction As New RFunction
    Private clsRgeomBarFunction As New RFunction
    Private clsRgeomBarFunction1 As New RFunction
    Private clsRgeomBarFunction2 As New RFunction
    Private clsGeomLollipopFunction As New RFunction
    Private clsBarAesFunction As New RFunction
    Private clsLevelsFunction As New RFunction
    Private clsSubsetFunction1 As New RFunction
    Private clsSubsetFunction2 As New RFunction
    Private clsPolarCoordFunction As New RFunction
    Private clsScaleYSymmetricFunction As New RFunction
    Private clsAesFunction1 As New RFunction
    Private clsAesFunction2 As New RFunction
    Private clsPieAesFunction As New RFunction
    Private clsLocalRaesFunction As New RFunction
    Private clsBaseOperator As New ROperator
    Private clsIsEqualToOperator1 As New ROperator
    Private clsIsEqualToOperator2 As New ROperator
    Private clsOpeningSubsetOperator1 As New ROperator
    Private clsOpeningSubsetOperator2 As New ROperator
    Private clsLabsFunction As New RFunction
    Private clsXlabFunction As New RFunction
    Private clsYlabFunction As New RFunction
    Private clsXScalecontinuousFunction As New RFunction
    Private clsYScalecontinuousFunction As New RFunction
    Private clsScaleXdiscretFunction As New RFunction
    Private clsExpansionFunction As New RFunction
    Private clsRFacetFunction As New RFunction
    Private clsThemeFuction As New RFunction
    Private dctThemeFunctions As New Dictionary(Of String, RFunction)
    Private bReset As Boolean = True
    Private bFirstLoad As Boolean = True
    Private bResetSubdialog As Boolean = True
    Private bResetBarLayerSubdialog As Boolean = True
    Private clsCoordPolarFunction As New RFunction
    Private clsCoordPolarStartOperator As New ROperator
    Private clsXScaleDateFunction As New RFunction
    Private clsYScaleDateFunction As New RFunction
    Private clsScaleFillViridisFunction As New RFunction
    Private clsScaleColourViridisFunction As New RFunction
    Private clsGeomTextFunction As New RFunction
    Private clsTextAesFunction As New RFunction
    Private clsAnnotateFunction As New RFunction
    Private clsForecatsInfreq As New RFunction
    Private clsForecatsReverse As New RFunction
    Private clsForecatsInfreqValue As New RFunction
    Private clsForecatsReverseValue As New RFunction
    Private clsReorderFunction As New RFunction
    Private clsReorderFunctionValue As New RFunction
    Private clsGeomTreemapAesFunction As New RFunction
    Private clsGeomTreemapFunction As New RFunction
    Private clsGeomTreemapTextFunction As New RFunction
    Private clsGeomTreemapTextAesFunction As New RFunction
    Private clsAsNumericFunction As New RFunction
    Private clsGeomTextWordcloudFunction As New RFunction
    Private clsGeomTextWordcloudAesFunction As New RFunction
    Private clsScaleSizeAreaFunction As New RFunction
    Private clsDummyFunction As New RFunction
    Private clsThemeFunction As New RFunction
    Private clsPointsFunction As New RFunction
    Private clsGeomLollipopAesFunction As New RFunction
    Private clsGgvennFunction As New RFunction
    Private clsVennAsDataFrameFunction As New RFunction
    Private clsVennLapplyFunction As New RFunction
    Private clsVennGetColumnsFunction As New RFunction
    Private clsVennReceiverFunction As New RFunction
    Private clsVennColNamesFunction As New RFunction
    Private clsVennAnonymousFunction As New RFunction
    Private clsVennAsCharacterFunction As New RFunction
    Private clsVennInOperator As New ROperator
    Private clsVennLevelsVectorFunction As New RFunction
    Private clsVennLevelsFunc As New RFunction
    Private clsVennFillColorFunction As New RFunction
    Private clsVennIsCharacterFunction As New RFunction
    Private clsVennIsNaFunction As New RFunction
    Private clsVennNotNaFunction As New RFunction
    Private clsVennTrimwsFunction As New RFunction
    Private clsVennNotEmptyOperator As New ROperator
    Private clsVennCharAndOperator1 As New ROperator
    Private clsVennCharAndOperator2 As New ROperator
    Private clsVennNotCharacterFunction As New RFunction
    Private clsVennFactorAndOperator As New ROperator
    Private clsVennOrOperator As New ROperator
    Private clsVennSelectFunction As New RFunction
    Private clsVennDataDollarOperator As New ROperator
    Private clsVennSplitFunction As New RFunction
    Private clsVennFacetDollarOperator As New ROperator
    Private clsVennUniqueFunction As New RFunction
    Private clsVennGgtitleFunction As New RFunction
    Private clsVennElementTextFunction As New RFunction
    Private clsVennFacetThemeFunction As New RFunction
    Private clsVennFacetPlotOperator As New ROperator
    Private clsVennFacetAnonFunction As New RFunction
    Private clsVennFacetLapplyFunction As New RFunction
    Private clsVennPatchworkFunction As New RFunction
    Private clsVennCharValuesAsCharFunc As New RFunction
    Private clsVennCharValuesIsNaFunc As New RFunction
    Private clsVennCharValuesNotNaFunc As New RFunction
    Private clsVennCharValuesTrimwsFunc As New RFunction
    Private clsVennCharValuesNotEmptyOp As New ROperator
    Private clsVennCharValuesAndOp As New ROperator

    Private clsFacetFunction As New RFunction
    'Private clsFacetVariablesOperator As New ROperator
    Private clsRowVarsFunction, clsColVarsFunction As New RFunction
    Private clsPipeOperator As New ROperator
    Private clsGroupByFunction As New RFunction

    Private ReadOnly strAscending As String = "Ascending"
    Private ReadOnly strDescending As String = "Descending"
    Private ReadOnly strReverse As String = "Reverse"
    Private ReadOnly strNone As String = "None"

    Private ReadOnly strFacetWrap As String = "Facet Wrap"
    Private ReadOnly strFacetRow As String = "Facet Row"
    Private ReadOnly strFacetCol As String = "Facet Column"
    Private ReadOnly strFacetRowAll As String = "Facet Row + O"
    Private ReadOnly strFacetColAll As String = "Facet Col + O"
    Private ReadOnly strFacetRowAndCol As String = "Facet Row & Col"
    Private ReadOnly strFacetRowAndColAll As String = "Facet Row & Col + O"

    Private ReadOnly strGgvenn As String = "ggvenn"
    Private ReadOnly strPatchwork As String = "patchwork"
    Private ReadOnly strWrapPlots As String = "wrap_plots"
    Private ReadOnly strShowOutsideChecked As String = "show_outside_checked"
    Private ReadOnly strDigitsChecked As String = "digits_checked"
    Private ReadOnly strVennPlot As String = "venn_plot"
    Private ReadOnly strBarPlot As String = "bar_plot"
    Private ReadOnly strColNamesParam As String = "col_names"
    Private ReadOnly strDataNameParam As String = "data_name"
    Private ReadOnly strVennTextVsNA As String = "Text (non-NA)"
    Private ReadOnly strCharacterDataType As String = "character"
    Private ReadOnly arrVennTrueLevels As String() = {"Yes", "TRUE", "1"}

    Private bNotSubdialogue As Boolean = False
    Private bUpdateComboOptions As Boolean = True
    Private bUpdatingParameters As Boolean = False
    Private bPopulatingVennLevels As Boolean = False
    Private strVennFactorLevel As String = ""

    'Parameter names for geoms
    Private strFirstParameterName As String = "geomfunc"
    Private strStatSummaryParameterName As String = "stat_summary"
    Private strAdditionalPointsParameterName As String = "add_jitter"
    Private strGeomParameterNames() As String = {strFirstParameterName, strStatSummaryParameterName, strAdditionalPointsParameterName}
    Private ReadOnly arrFacetOptions As String() = {strFacetWrap, strFacetRow, strFacetCol, strFacetRowAll, strFacetColAll, strFacetRowAndCol, strFacetRowAndColAll, strNone}
    Private ReadOnly arrVennFacetOptions As String() = {strFacetWrap, strFacetRow, strFacetCol, strNone}
    Private ReadOnly strShowOutsideParam As String = "show_outside"

    Private Sub dlgBarAndPieChart_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If bFirstLoad Then
            InitialiseDialog()
            bFirstLoad = False
        End If
        If bReset Then
            SetDefaults()
        End If
        SetRCodeForControls(bReset)
        bReset = False
        TestOkEnabled()
        autoTranslate(Me)
    End Sub

    Private Sub InitialiseDialog()
        Dim clsCoordFlipFunc As New RFunction
        Dim clsCoordFlipParam As New RParameter
        Dim clsRCoordPolarFunction As New RFunction
        Dim dctPositionPairs As New Dictionary(Of String, String)
        Dim dctStatOptions As New Dictionary(Of String, String)
        Dim dctLabelColours As New Dictionary(Of String, String)
        Dim dctLollipopColours As New Dictionary(Of String, String)
        Dim dctLabelPositions As New Dictionary(Of String, String)
        Dim dctLabelSizes As New Dictionary(Of String, String)
        Dim dctLayout As New Dictionary(Of String, String)
        Dim dctStart As New Dictionary(Of String, String)
        Dim dctPlace As New Dictionary(Of String, String)
        Dim dctLegendPosition As New Dictionary(Of String, String)
        Dim dctVennShowOutside As New Dictionary(Of String, String)

        ucrBase.clsRsyntax.bExcludeAssignedFunctionOutput = False
        ucrBase.clsRsyntax.iCallType = 3
        ucrBase.iHelpTopicID = 438

        ucrPnlOptions.AddRadioButton(rdoFrequency)
        ucrPnlOptions.AddRadioButton(rdoPercent)
        ucrPnlOptions.AddRadioButton(rdoValue)
        ucrPnlOptions.AddRadioButton(rdoTreeMap)
        ucrPnlOptions.AddRadioButton(rdoWordCloud)
        ucrPnlOptions.AddRadioButton(rdoVennDiagram)

        ucrPnlOptions.AddFunctionNamesCondition(rdoFrequency, {"coordpolar", "geom_bar", "geom_text"})
        ucrPnlOptions.AddFunctionNamesCondition(rdoValue, {"coordpolar", "geom_bar", "geom_text", "geom_lollipop"})
        ucrPnlOptions.AddFunctionNamesCondition(rdoTreeMap, {"geom_treemap", "geom_treemap_text"})
        ucrPnlOptions.AddFunctionNamesCondition(rdoWordCloud, {"geom_text_wordcloud", "scale_size_area"})
        ucrPnlOptions.AddFunctionNamesCondition(rdoVennDiagram, {strGgvenn, strWrapPlots})

        ucrPnlOptions.AddToLinkedControls({ucrChkFlipCoordinates, ucrChkPolarCoordinates, ucrReceiverByFactor, ucrInputBarChartPositions, ucrChkAddLabelsText, ucrVariablesAsFactorForBarChart, ucrChkBacktoback}, {rdoFrequency, rdoValue}, bNewLinkedHideIfParameterMissing:=True)
        ucrPnlOptions.AddToLinkedControls({ucrReceiverX, ucrChkReorderValue, ucrInputAddReorder, ucrChkLollipop}, {rdoValue}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True)
        ucrPnlOptions.AddToLinkedControls({ucrChkReorderFrequency, ucrChkBinWidth, ucrInputAddReorder}, {rdoFrequency}, bNewLinkedHideIfParameterMissing:=True)
        ucrPnlOptions.AddToLinkedControls({ucrReceiverArea, ucrReceiverFill, ucrChkLayout, ucrChkStart, ucrChkAddLabelsTreemap}, {rdoTreeMap}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True)
        ucrPnlOptions.AddToLinkedControls({ucrReceiverWordcloudAngle, ucrReceiverWordcloudColor, ucrReceiverWordcloudLabel, ucrReceiverWordcloudSize, ucrChkIncreaseSize}, {rdoWordCloud}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True)
        ucrPnlOptions.AddToLinkedControls({ucrReceiverVenn, ucrChkVennCounts, ucrChkVennPercentages, ucrChkVennShowOutside, ucrChkVennDecimals}, {rdoVennDiagram}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True)
        ucrPnlOptions.AddToLinkedControls({ucrInputVennFactorLevel}, {rdoVennDiagram}, bNewLinkedHideIfParameterMissing:=True)
        ucrPnlOptions.AddToLinkedControls({ucr1stFactorReceiver, ucrInputStation}, {rdoFrequency, rdoValue, rdoTreeMap, rdoWordCloud, rdoVennDiagram}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True)
        ucrPnlOptions.AddToLinkedControls({ucrChkLegend}, {rdoFrequency, rdoValue, rdoTreeMap, rdoWordCloud}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True)

        ucrReceiverByFactor.SetLinkedDisplayControl(lblByFactor)
        ucrReceiverX.SetLinkedDisplayControl(lblXvariable)
        ucrInputBarChartPositions.SetLinkedDisplayControl(lblPosition)
        ucrReceiverArea.SetLinkedDisplayControl(lblArea)
        ucrReceiverFill.SetLinkedDisplayControl(lblFill)
        ucrReceiverWordcloudLabel.SetLinkedDisplayControl(lblWordcloudLabel)
        ucrReceiverWordcloudSize.SetLinkedDisplayControl(lblWordcloudSize)
        ucrReceiverWordcloudColor.SetLinkedDisplayControl(lblWordcloudColor)
        ucrReceiverWordcloudAngle.SetLinkedDisplayControl(lblWordcloudAngle)
        ucrReceiverVenn.SetLinkedDisplayControl(lblVennColumns)

        ucrBarChartSelector.SetParameter(New RParameter("data", 0, bNewIncludeArgumentName:=False))
        ucrBarChartSelector.SetParameterIsrfunction()

        ucrVariablesAsFactorForBarChart.SetParameterIsString()
        ucrVariablesAsFactorForBarChart.Selector = ucrBarChartSelector
        ucrVariablesAsFactorForBarChart.SetFactorReceiver(ucrReceiverByFactor)
        ucrVariablesAsFactorForBarChart.strSelectorHeading = "Variables"
        ucrVariablesAsFactorForBarChart.SetValuesToIgnore({Chr(34) & Chr(34)})
        ucrVariablesAsFactorForBarChart.bAddParameterIfEmpty = True

        ucrReceiverX.Selector = ucrBarChartSelector
        ucrReceiverX.strSelectorHeading = "X Variable"
        ucrReceiverX.bWithQuotes = False
        ucrReceiverX.SetParameterIsString()

        ucrReceiverByFactor.Selector = ucrBarChartSelector
        ucrReceiverByFactor.SetIncludedDataTypes({"factor"})
        ucrReceiverByFactor.strSelectorHeading = "Factors"
        ucrReceiverByFactor.bWithQuotes = False
        ucrReceiverByFactor.SetParameterIsString()

        ucrReceiverArea.SetParameter(New RParameter("area", 0))
        ucrReceiverArea.bWithQuotes = False
        ucrReceiverArea.SetParameterIsString()
        ucrReceiverArea.Selector = ucrBarChartSelector
        ucrReceiverArea.SetIncludedDataTypes({"numeric", "factor"})

        ucrReceiverFill.SetParameter(New RParameter("fill", 1))
        ucrReceiverFill.SetParameterIsString()
        ucrReceiverFill.bWithQuotes = False
        ucrReceiverFill.Selector = ucrBarChartSelector

        ttArea.SetToolTip(ucrReceiverArea.txtReceiverSingle, "A numeric-type variable that gives the area of each tile, or rectangle")
        ttFill.SetToolTip(ucrReceiverFill.txtReceiverSingle, "A scale to fill each tile or rectangle. This may be the same as the variable used for the areas")

        ucrReceiverLabel.SetParameter(New RParameter("label", 0))
        ucrReceiverLabel.SetParameterIsString()
        ucrReceiverLabel.bWithQuotes = False
        ucrReceiverLabel.Selector = ucrBarChartSelector

        ucrReceiverWordcloudLabel.SetParameter(New RParameter("label", 0))
        ucrReceiverWordcloudLabel.SetParameterIsString()
        ucrReceiverWordcloudLabel.bWithQuotes = False
        ucrReceiverWordcloudLabel.Selector = ucrBarChartSelector

        ucrReceiverWordcloudSize.SetParameter(New RParameter("size", 1))
        ucrReceiverWordcloudSize.SetParameterIsString()
        ucrReceiverWordcloudSize.bWithQuotes = False
        ucrReceiverWordcloudSize.Selector = ucrBarChartSelector

        ucrReceiverWordcloudColor.SetParameter(New RParameter("color", 2))
        ucrReceiverWordcloudColor.SetParameterIsString()
        ucrReceiverWordcloudColor.bWithQuotes = False
        ucrReceiverWordcloudColor.Selector = ucrBarChartSelector

        ucrReceiverWordcloudAngle.SetParameter(New RParameter("angle", 3))
        ucrReceiverWordcloudAngle.SetParameterIsString()
        ucrReceiverWordcloudAngle.bWithQuotes = False
        ucrReceiverWordcloudAngle.Selector = ucrBarChartSelector

        ucrReceiverVenn.SetParameter(New RParameter(strColNamesParam, 1))
        ucrReceiverVenn.Selector = ucrBarChartSelector
        ucrReceiverVenn.SetIncludedDataTypes({"factor", "logical", strCharacterDataType})
        ucrReceiverVenn.strSelectorHeading = "Factors, Logicals and Characters"
        ucrReceiverVenn.SetParameterIsString()

        ucrChkVennCounts.SetText("Counts")
        ucrChkVennCounts.SetParameter(New RParameter("show_counts", 1))
        ucrChkVennCounts.SetValuesCheckedAndUnchecked("TRUE", "FALSE")
        ucrChkVennCounts.SetRDefault("TRUE")

        ucrChkVennPercentages.SetText("Percentages")
        ucrChkVennPercentages.SetParameter(New RParameter("show_percentage", 2))
        ucrChkVennPercentages.SetValuesCheckedAndUnchecked("TRUE", "FALSE")

        ucrChkVennShowOutside.SetText("Show Outside")
        ucrChkVennShowOutside.SetParameter(New RParameter(strShowOutsideChecked, 1))
        ucrChkVennShowOutside.SetValuesCheckedAndUnchecked("TRUE", "FALSE")
        ucrChkVennShowOutside.AddToLinkedControls({ucrInputVennShowOutside}, {True}, bNewLinkedAddRemoveParameter:=False, bNewLinkedHideIfParameterMissing:=True, bNewLinkedChangeToDefaultState:=True, objNewDefaultState:=strNone)

        ucrInputVennShowOutside.SetParameter(New RParameter(strShowOutsideParam, 5))
        dctVennShowOutside.Add(strNone, Chr(34) & "none" & Chr(34))
        dctVennShowOutside.Add("Always", Chr(34) & "always" & Chr(34))
        ucrInputVennShowOutside.SetItems(dctVennShowOutside)
        ucrInputVennShowOutside.SetDropDownStyleAsNonEditable()

        ucrChkVennDecimals.SetText("Decimals")
        ucrChkVennDecimals.SetParameter(New RParameter(strDigitsChecked, 2))
        ucrChkVennDecimals.SetValuesCheckedAndUnchecked("TRUE", "FALSE")
        ucrChkVennDecimals.AddToLinkedControls({ucrNudVennDecimals}, {True}, bNewLinkedAddRemoveParameter:=False, bNewLinkedHideIfParameterMissing:=True, bNewLinkedChangeToDefaultState:=True, objNewDefaultState:="0")

        ucrNudVennDecimals.SetParameter(New RParameter("digits", 3))
        ucrNudVennDecimals.DecimalPlaces = 0
        ucrNudVennDecimals.Increment = 1
        ucrNudVennDecimals.Minimum = 0
        ucrNudVennDecimals.Maximum = 2

        ucrInputVennFactorLevel.bAllowNonConditionValues = True
        ucrInputVennFactorLevel.SetDropDownStyleAsNonEditable()
        ucrInputVennFactorLevel.SetLinkedDisplayControl(lblVennFactorLevel)

        ucrSaveBar.SetIsComboBox()
        ucrSaveBar.SetCheckBoxText("Store Graph")
        ucrSaveBar.SetDataFrameSelector(ucrBarChartSelector.ucrAvailableDataFrames)
        ucrSaveBar.SetSaveTypeAsGraph()
        ucrSaveBar.SetPrefix(strBarPlot)
        ucrSaveBar.SetAssignToIfUncheckedValue("last_graph")

        clsCoordFlipFunc.SetPackageName("ggplot2")
        clsCoordFlipFunc.SetRCommand("coord_flip")
        clsCoordFlipParam.SetArgumentName("coord_flip")
        clsCoordFlipParam.SetArgument(clsCoordFlipFunc)
        ucrChkFlipCoordinates.SetText("Flip Coordinates")
        ucrChkFlipCoordinates.SetParameter(clsCoordFlipParam, bNewChangeParameterValue:=False, bNewAddRemoveParameter:=True)

        ucrChkBacktoback.SetText("Back to back")
        ucrChkBacktoback.SetParameter(New RParameter("labels", 0))
        ucrChkBacktoback.SetValueIfChecked("abs")

        ucrChkPolarCoordinates.SetText("Polar")
        ucrChkPolarCoordinates.SetParameter(New RParameter("theta"))
        ucrChkPolarCoordinates.SetValueIfChecked(Chr(34) & "y" & Chr(34))
        ucrChkPolarCoordinates.AddToLinkedControls({ucrPnlPolar}, {True}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True)

        ucrPnlPolar.AddRadioButton(rdoPie)
        ucrPnlPolar.AddRadioButton(rdoDonut)

        ucrInputBarChartPositions.SetParameter(New RParameter("position", 0))
        dctPositionPairs.Add("Stack", Chr(34) & "stack" & Chr(34))
        dctPositionPairs.Add("Fill", Chr(34) & "fill" & Chr(34))
        dctPositionPairs.Add("Dodge", Chr(34) & "dodge" & Chr(34))
        dctPositionPairs.Add("Identity", Chr(34) & "identity" & Chr(34))
        dctPositionPairs.Add("Jitter", Chr(34) & "jitter" & Chr(34))
        dctPositionPairs.Add("Stack in reverse", "position_stack(reverse = TRUE)")
        dctPositionPairs.Add("Fill in reverse", "position_fill(reverse = TRUE)")
        ucrInputBarChartPositions.SetItems(dctPositionPairs)
        ucrInputBarChartPositions.SetDropDownStyleAsNonEditable()
        ucrInputBarChartPositions.SetRDefault(Chr(34) & "stack" & Chr(34))

        ucrInputLabelColour.SetParameter(New RParameter("colour", 4))
        dctLabelColours.Add("Black", Chr(34) & "black" & Chr(34))
        dctLabelColours.Add("White", Chr(34) & "white" & Chr(34))
        ucrInputLabelColour.SetItems(dctLabelColours)
        ucrInputLabelColour.bAllowNonConditionValues = True

        ucrInputLabelPosition.SetParameter(New RParameter("vjust", 2))
        dctLabelPositions.Add("Out", "-0.25")
        dctLabelPositions.Add("In", "1.5")
        ucrInputLabelPosition.SetItems(dctLabelPositions)
        ucrInputLabelPosition.SetDropDownStyleAsNonEditable()

        ucrInputLabelSize.SetParameter(New RParameter("size", 5))
        dctLabelSizes.Add("Default", "4")
        dctLabelSizes.Add("Small", "3")
        dctLabelSizes.Add("Big", "7")
        ucrInputLabelSize.SetItems(dctLabelSizes)
        ucrInputLabelSize.SetDropDownStyleAsNonEditable()

        ucrChkAddLabelsText.SetText("Add Labels")
        ucrChkAddLabelsText.AddParameterPresentCondition(True, "geom_text")
        ucrChkAddLabelsText.AddParameterPresentCondition(False, "geom_text", False)
        ucrChkAddLabelsText.AddToLinkedControls({ucrInputLabelPosition, ucrInputLabelSize, ucrInputLabelColour}, {True}, bNewLinkedHideIfParameterMissing:=True)
        ucrInputLabelColour.SetLinkedDisplayControl(lblLabelColour)
        ucrInputLabelPosition.SetLinkedDisplayControl(lblLabelPosition)
        ucrInputLabelSize.SetLinkedDisplayControl(lblLabelSize)

        ucrChkAddLabelsTreemap.SetText("Add Labels")
        ucrChkAddLabelsTreemap.AddParameterPresentCondition(True, "geom_treemap_text")
        ucrChkAddLabelsTreemap.AddParameterPresentCondition(False, "geom_treemap_text", False)
        ucrChkAddLabelsTreemap.AddToLinkedControls({ucrInputPlace, ucrReceiverLabel}, {True}, bNewLinkedHideIfParameterMissing:=True)
        ucrInputPlace.SetLinkedDisplayControl(lblPlace)
        ucrReceiverLabel.SetLinkedDisplayControl(lblLabel)

        ucrNudLollipopSize.SetParameter(New RParameter("point.size", 1))
        ucrNudLollipopSize.DecimalPlaces = 0
        ucrNudLollipopSize.Increment = 1
        ucrNudLollipopSize.Minimum = 1
        ucrNudLollipopSize.Maximum = 15

        ucrChkBinWidth.SetText("Binwidth")
        ucrChkBinWidth.AddToLinkedControls({ucrInputWidth}, {True}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True, bNewLinkedChangeToDefaultState:=True, objNewDefaultState:=1.5)

        ucrInputWidth.SetParameter(New RParameter("binwidth", 3))
        ucrInputWidth.SetValidationTypeAsNumeric()

        ucrChkLollipop.SetText("Lollipop")
        ucrChkLollipop.AddParameterPresentCondition(True, "geom_lollipop")
        ucrChkLollipop.AddParameterPresentCondition(False, "geom_lollipop", False)
        ucrChkLollipop.AddToLinkedControls({ucrNudLollipopSize}, {True}, bNewLinkedHideIfParameterMissing:=True)
        ucrNudLollipopSize.SetLinkedDisplayControl(lblLollipopSize)

        ucrInputAddReorder.SetItems({strAscending, strDescending, strReverse, strNone})
        ucrInputAddReorder.SetDropDownStyleAsNonEditable()
        ucrInputAddReorder.SetLinkedDisplayControl(lblReorder)

        ucrInputReorderX.SetItems({strAscending, strDescending, strReverse, strNone})
        ucrInputReorderX.SetDropDownStyleAsNonEditable()

        ucrInputReorderValue.SetItems({strAscending, strDescending, strReverse, strNone})
        ucrInputReorderValue.SetDropDownStyleAsNonEditable()
        ucrChkReorderValue.SetText("Reorder")
        ucrChkReorderValue.AddFunctionNamesCondition(True, "reorder", True)
        ucrChkReorderValue.AddFunctionNamesCondition(False, "reorder", False)
        ucrChkReorderValue.AddToLinkedControls(ucrInputReorderValue, {True}, bNewLinkedHideIfParameterMissing:=True, bNewLinkedChangeToDefaultState:=True, objNewDefaultState:="None")

        ucrChkReorderFrequency.SetText("Reorder")
        ucrChkReorderFrequency.SetParameter(New RParameter("Checked", iNewPosition:=0))
        ucrChkReorderFrequency.SetValuesCheckedAndUnchecked("TRUE", "FALSE")
        ucrChkReorderFrequency.AddToLinkedControls(ucrInputReorderX, {True}, bNewLinkedHideIfParameterMissing:=True, bNewLinkedAddRemoveParameter:=True, bNewLinkedChangeToDefaultState:=True, objNewDefaultState:="None")

        ucrInputLayout.SetParameter(New RParameter("layout", 2))
        dctLayout.Add("Squarified", Chr(34) & "squarified" & Chr(34))
        dctLayout.Add("Scol", Chr(34) & "scol" & Chr(34))
        dctLayout.Add("Srow", Chr(34) & "srow" & Chr(34))
        dctLayout.Add("Fixed", Chr(34) & "fixed" & Chr(34))
        ucrInputLayout.SetItems(dctLayout)
        ucrInputLayout.SetRDefault(Chr(34) & "squarified" & Chr(34))
        ucrInputLayout.SetDropDownStyleAsNonEditable()
        ucrChkLayout.SetText("Layout")
        ucrChkLayout.AddToLinkedControls(ucrInputLayout, {True}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True)

        ucrInputStart.SetParameter(New RParameter("start", 3))
        dctStart.Add("Bottomleft", Chr(34) & "bottomleft" & Chr(34))
        dctStart.Add("Topleft", Chr(34) & "topleft" & Chr(34))
        dctStart.Add("Topright", Chr(34) & "topright" & Chr(34))
        dctStart.Add("Bottomright", Chr(34) & "bottomright" & Chr(34))
        ucrInputStart.SetItems(dctStart)
        ucrInputStart.SetRDefault(Chr(34) & "bottomleft" & Chr(34))
        ucrInputStart.SetDropDownStyleAsNonEditable()
        ucrChkStart.SetText("Start")
        ucrChkStart.AddToLinkedControls(ucrInputStart, {True}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True)

        ucrInputPlace.SetParameter(New RParameter("place", 1))
        dctPlace.Add("Middle", Chr(34) & "middle" & Chr(34))
        dctPlace.Add("Bottom", Chr(34) & "bottom" & Chr(34))
        dctPlace.Add("Top", Chr(34) & "top" & Chr(34))
        dctPlace.Add("Topleft", Chr(34) & "topleft" & Chr(34))
        dctPlace.Add("Topright", Chr(34) & "topright" & Chr(34))
        ucrInputPlace.SetItems(dctPlace)
        ucrInputPlace.SetRDefault(Chr(34) & "middle" & Chr(34))
        ucrInputPlace.SetDropDownStyleAsNonEditable()

        ucrChkLegend.SetText("Legend:")
        ucrChkLegend.AddToLinkedControls({ucrInputLegendPosition}, {True}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True, bNewLinkedChangeToDefaultState:=True, objNewDefaultState:="None")
        ucrInputLegendPosition.SetDropDownStyleAsNonEditable()
        ucrInputLegendPosition.SetParameter(New RParameter("legend.position"))
        dctLegendPosition.Add("None", Chr(34) & "none" & Chr(34))
        dctLegendPosition.Add("Left", Chr(34) & "left" & Chr(34))
        dctLegendPosition.Add("Right", Chr(34) & "right" & Chr(34))
        dctLegendPosition.Add("Top", Chr(34) & "top" & Chr(34))
        dctLegendPosition.Add("Bottom", Chr(34) & "bottom" & Chr(34))
        ucrInputLegendPosition.SetItems(dctLegendPosition)
        ucrChkLegend.AddParameterPresentCondition(True, "legend.position")
        ucrChkLegend.AddParameterPresentCondition(False, "legend.position", False)

        ucr1stFactorReceiver.SetParameter(New RParameter("rows", bNewIncludeArgumentName:=False))
        ucr1stFactorReceiver.Selector = ucrBarChartSelector
        ucr1stFactorReceiver.SetIncludedDataTypes({"factor"})
        ucr1stFactorReceiver.strSelectorHeading = "Factors"
        ucr1stFactorReceiver.bWithQuotes = False
        ucr1stFactorReceiver.SetParameterIsString()
        ucr1stFactorReceiver.SetValuesToIgnore({"."})
        ucr1stFactorReceiver.SetParameterPosition(0)
        ucr1stFactorReceiver.SetLinkedDisplayControl(lblFacetBy)

        ucrInputStation.SetDropDownStyleAsNonEditable()
        ucrInputStation.SetItems(arrFacetOptions)

        ucrNudMaxSize.SetParameter(New RParameter("max_size", 0))
        ucrChkIncreaseSize.SetText("Increase size")
        ucrChkIncreaseSize.AddToLinkedControls(ucrNudMaxSize, {True}, bNewLinkedAddRemoveParameter:=True, bNewLinkedHideIfParameterMissing:=True, bNewLinkedChangeToDefaultState:=True, objNewDefaultState:=20)
        ucrChkIncreaseSize.AddParameterPresentCondition(True, "max_size")
        ucrChkIncreaseSize.AddParameterPresentCondition(False, "max_size", False)

        Dim dctVennPalettes As New Dictionary(Of String, String)
        ucrInputVennPalette.SetParameter(New RParameter("name", 1, bNewIncludeArgumentName:=False))
        For Each strPalette As String In {"Set1", "Set2", "Set3", "Dark2", "Paired", "Accent", "Pastel1", "Pastel2"}
            dctVennPalettes.Add(strPalette, Chr(34) & strPalette & Chr(34))
        Next
        ucrInputVennPalette.SetItems(dctVennPalettes)
        ucrInputVennPalette.SetDropDownStyleAsNonEditable()
        ucrInputVennPalette.SetLinkedDisplayControl(lblVennPalette)

        ucrNudAlpha.SetParameter(New RParameter("fill_alpha", 7))
        ucrNudAlpha.SetMinMax(0, 1)
        ucrNudAlpha.DecimalPlaces = 2
        ucrNudAlpha.Increment = 0.05
        ucrNudAlpha.SetLinkedDisplayControl(lblVennAlpha)

        ucrPnlOptions.AddToLinkedControls({ucrInputVennPalette, ucrNudAlpha}, {rdoVennDiagram}, bNewLinkedHideIfParameterMissing:=True)

    End Sub

    Private Sub SetDefaults()
        bResetLineLayerSubdialog = True
        strVennFactorLevel = ""
        clsBaseOperator = New ROperator
        clsIsEqualToOperator1 = New ROperator
        clsIsEqualToOperator2 = New ROperator
        clsOpeningSubsetOperator2 = New ROperator
        clsOpeningSubsetOperator1 = New ROperator
        clsRggplotFunction = New RFunction
        clsRgeomBarFunction = New RFunction
        clsRgeomBarFunction1 = New RFunction
        clsRgeomBarFunction2 = New RFunction
        clsGeomLollipopFunction = New RFunction
        clsBarAesFunction = New RFunction
        clsPieAesFunction = New RFunction
        clsLevelsFunction = New RFunction
        clsSubsetFunction1 = New RFunction
        clsSubsetFunction2 = New RFunction
        clsAesFunction1 = New RFunction
        clsAesFunction2 = New RFunction
        clsScaleYSymmetricFunction = New RFunction
        clsPolarCoordFunction = New RFunction
        clsScaleXdiscretFunction = New RFunction
        clsExpansionFunction = New RFunction
        clsGeomTextFunction = New RFunction
        clsTextAesFunction = New RFunction
        clsForecatsInfreq = New RFunction
        clsForecatsReverse = New RFunction
        clsForecatsInfreqValue = New RFunction
        clsForecatsReverseValue = New RFunction
        clsReorderFunction = New RFunction
        clsReorderFunctionValue = New RFunction
        clsGeomTreemapAesFunction = New RFunction
        clsGeomTreemapFunction = New RFunction
        clsGeomTreemapTextAesFunction = New RFunction
        clsGeomTreemapTextFunction = New RFunction
        clsAsNumericFunction = New RFunction
        clsGeomTextWordcloudFunction = New RFunction
        clsGeomTextWordcloudAesFunction = New RFunction
        clsScaleSizeAreaFunction = New RFunction
        clsDummyFunction = New RFunction
        clsPointsFunction = New RFunction
        clsGeomLollipopAesFunction = New RFunction
        clsFacetFunction = New RFunction
        clsRowVarsFunction = New RFunction
        clsColVarsFunction = New RFunction
        clsPipeOperator = New ROperator
        clsGroupByFunction = New RFunction
        clsGgvennFunction = New RFunction
        clsVennAsDataFrameFunction = New RFunction
        clsVennLapplyFunction = New RFunction
        clsVennGetColumnsFunction = New RFunction
        clsVennReceiverFunction = New RFunction
        clsVennColNamesFunction = New RFunction
        clsVennAnonymousFunction = New RFunction
        clsVennAsCharacterFunction = New RFunction
        clsVennInOperator = New ROperator
        clsVennLevelsVectorFunction = New RFunction
        clsVennLevelsFunc = New RFunction
        clsVennFillColorFunction = New RFunction
        clsVennIsCharacterFunction = New RFunction
        clsVennIsNaFunction = New RFunction
        clsVennNotNaFunction = New RFunction
        clsVennTrimwsFunction = New RFunction
        clsVennNotEmptyOperator = New ROperator
        clsVennCharAndOperator1 = New ROperator
        clsVennCharAndOperator2 = New ROperator
        clsVennNotCharacterFunction = New RFunction
        clsVennFactorAndOperator = New ROperator
        clsVennOrOperator = New ROperator
        clsVennSelectFunction = New RFunction
        clsVennDataDollarOperator = New ROperator
        clsVennSplitFunction = New RFunction
        clsVennFacetDollarOperator = New ROperator
        clsVennUniqueFunction = New RFunction
        clsVennGgtitleFunction = New RFunction
        clsVennElementTextFunction = New RFunction
        clsVennFacetThemeFunction = New RFunction
        clsVennFacetPlotOperator = New ROperator
        clsVennFacetAnonFunction = New RFunction
        clsVennFacetLapplyFunction = New RFunction
        clsVennPatchworkFunction = New RFunction
        clsVennCharValuesAsCharFunc = New RFunction
        clsVennCharValuesIsNaFunc = New RFunction
        clsVennCharValuesNotNaFunc = New RFunction
        clsVennCharValuesTrimwsFunc = New RFunction
        clsVennCharValuesNotEmptyOp = New ROperator
        clsVennCharValuesAndOp = New ROperator

        ucrBase.clsRsyntax.ClearCodes()
        ucrInputStation.SetName(strFacetWrap)
        ucrInputStation.bUpdateRCodeFromControl = True

        ucrBarChartSelector.Reset()
        ucrBarChartSelector.SetGgplotFunction(clsBaseOperator)
        ucrVariablesAsFactorForBarChart.SetMeAsReceiver()
        ucrSaveBar.Reset()
        bResetSubdialog = True
        bResetBarLayerSubdialog = True

        ucrInputAddReorder.SetName(strNone)
        ucrInputAddReorder.bUpdateRCodeFromControl = True

        ucrInputReorderX.bUpdateRCodeFromControl = True

        ucrInputReorderValue.bUpdateRCodeFromControl = True

        'Temp fix: Set panel conditions properly!
        rdoPie.Checked = True
        rdoFrequency.Checked = True

        clsDummyFunction.AddParameter("Checked", "FALSE", iPosition:=0)
        clsDummyFunction.AddParameter(strShowOutsideChecked, "FALSE", iPosition:=1)
        clsDummyFunction.AddParameter(strDigitsChecked, "FALSE", iPosition:=2)

        clsBaseOperator.SetOperation("+")
        clsBaseOperator.AddParameter("ggplot", clsRFunctionParameter:=clsRggplotFunction, iPosition:=0)
        clsBaseOperator.AddParameter("geom_bar", clsRFunctionParameter:=clsRgeomBarFunction, iPosition:=2)

        clsScaleXdiscretFunction.SetRCommand("scale_x_discrete")
        clsScaleXdiscretFunction.AddParameter("expand", clsRFunctionParameter:=clsExpansionFunction, iPosition:=0)

        clsExpansionFunction.SetRCommand("expansion")
        clsExpansionFunction.AddParameter("add", "c(" & 2 & "," & 0 & ")", iPosition:=0)

        clsPolarCoordFunction.SetPackageName("ggplot2")
        clsPolarCoordFunction.SetRCommand("coord_polar")

        clsRgeomBarFunction.SetPackageName("ggplot2")
        clsRgeomBarFunction.SetRCommand("geom_bar")
        clsRgeomBarFunction.AddParameter("position", Chr(34) & "stack" & Chr(34), iPosition:=0)

        clsRggplotFunction.SetPackageName("ggplot2")
        clsRggplotFunction.SetRCommand("ggplot")
        clsRggplotFunction.AddParameter("mapping", clsRFunctionParameter:=clsBarAesFunction, iPosition:=1)

        clsGeomLollipopFunction.SetPackageName("ggalt")
        clsGeomLollipopFunction.SetRCommand("geom_lollipop")
        clsGeomLollipopFunction.AddParameter("point.size", "1", iPosition:=1)

        clsGeomLollipopAesFunction.SetPackageName("ggplot2")
        clsGeomLollipopAesFunction.SetRCommand("aes")

        clsBarAesFunction.SetPackageName("ggplot2")
        clsBarAesFunction.SetRCommand("aes")

        clsPieAesFunction.SetPackageName("ggplot2")
        clsPieAesFunction.SetRCommand("aes")

        clsForecatsReverse.SetPackageName("forcats")
        clsForecatsReverse.SetRCommand("fct_rev")

        clsForecatsInfreq.SetPackageName("forcats")
        clsForecatsInfreq.SetRCommand("fct_infreq")

        clsForecatsReverseValue.SetPackageName("forcats")
        clsForecatsReverseValue.SetRCommand("fct_rev")

        clsForecatsInfreqValue.SetPackageName("forcats")
        clsForecatsInfreqValue.SetRCommand("fct_infreq")

        clsReorderFunctionValue.SetRCommand("reorder")

        clsReorderFunction.SetRCommand("reorder")

        clsAesFunction1.SetRCommand("aes")

        clsAesFunction2.SetRCommand("aes")

        clsLevelsFunction.SetRCommand("levels")

        clsPointsFunction.SetPackageName("ggplot2")
        clsPointsFunction.SetRCommand("geom_point")
        clsPointsFunction.AddParameter("size", "3", iPosition:=0)
        clsPointsFunction.AddParameter("colour", Chr(34) & "red" & Chr(34), iPosition:=1)

        clsIsEqualToOperator1.SetOperation("==")
        clsIsEqualToOperator1.AddParameter("right", clsROperatorParameter:=clsOpeningSubsetOperator1, iPosition:=1)

        clsIsEqualToOperator2.SetOperation("==")
        clsIsEqualToOperator2.AddParameter("right", clsROperatorParameter:=clsOpeningSubsetOperator2, iPosition:=1)

        clsOpeningSubsetOperator1.SetOperation("[")
        clsOpeningSubsetOperator1.AddParameter("left", clsRFunctionParameter:=clsLevelsFunction, iPosition:=0)
        clsOpeningSubsetOperator1.AddParameter("right", "2]", iPosition:=1)
        clsOpeningSubsetOperator1.bSpaceAroundOperation = False
        clsOpeningSubsetOperator1.bBrackets = False

        clsOpeningSubsetOperator2.SetOperation("[")
        clsOpeningSubsetOperator2.AddParameter("left", clsRFunctionParameter:=clsLevelsFunction, iPosition:=0)
        clsOpeningSubsetOperator2.AddParameter("right", "1]", iPosition:=1)
        clsOpeningSubsetOperator2.bSpaceAroundOperation = False
        clsOpeningSubsetOperator2.bBrackets = False

        clsSubsetFunction1.SetRCommand("subset")

        clsRgeomBarFunction1.SetPackageName("ggplot2")
        clsRgeomBarFunction1.SetRCommand("geom_bar")
        clsRgeomBarFunction1.AddParameter("data", clsRFunctionParameter:=clsSubsetFunction1, iPosition:=0)
        clsRgeomBarFunction1.AddParameter("aes", clsRFunctionParameter:=clsAesFunction1, iPosition:=1)

        clsRgeomBarFunction2.SetPackageName("ggplot2")
        clsRgeomBarFunction2.SetRCommand("geom_bar")
        clsRgeomBarFunction2.AddParameter("data", clsRFunctionParameter:=clsSubsetFunction2, iPosition:=0)

        clsSubsetFunction2.SetRCommand("subset")

        clsScaleYSymmetricFunction.SetPackageName("lemon")
        clsScaleYSymmetricFunction.SetRCommand("scale_y_symmetric")

        clsTextAesFunction.SetPackageName("ggplot2")
        clsTextAesFunction.SetRCommand("aes")
        clsTextAesFunction.AddParameter("label", "..count..", iPosition:=0)

        clsGeomTextFunction.SetPackageName("ggplot2")
        clsGeomTextFunction.SetRCommand("geom_text")
        clsGeomTextFunction.AddParameter("mapping", clsRFunctionParameter:=clsTextAesFunction, iPosition:=1)
        clsGeomTextFunction.AddParameter("colour", "black", iPosition:=4)
        clsGeomTextFunction.AddParameter("vjust", "-0.25", iPosition:=2)
        clsGeomTextFunction.AddParameter("size", "4", iPosition:=5)

        clsGeomTreemapFunction.SetPackageName("treemapify")
        clsGeomTreemapFunction.SetRCommand("geom_treemap")
        clsGeomTreemapFunction.AddParameter("layout", Chr(34) & "squarified" & Chr(34), iPosition:=0)
        clsGeomTreemapFunction.AddParameter("start", Chr(34) & "bottomleft" & Chr(34), iPosition:=1)

        clsGeomTreemapTextFunction.SetPackageName("treemapify")
        clsGeomTreemapTextFunction.SetRCommand("geom_treemap_text")
        clsGeomTreemapTextFunction.AddParameter("mapping", clsRFunctionParameter:=clsGeomTreemapTextAesFunction, iPosition:=0)
        clsGeomTreemapTextFunction.AddParameter("layout", Chr(34) & "squarified" & Chr(34), iPosition:=1)
        clsGeomTreemapTextFunction.AddParameter("place", Chr(34) & "middle" & Chr(34), iPosition:=2)

        clsGeomTreemapAesFunction.SetPackageName("ggplot2")
        clsGeomTreemapAesFunction.SetRCommand("aes")
        clsGeomTreemapAesFunction.AddParameter("area", clsRFunctionParameter:=clsAsNumericFunction, iPosition:=0)

        clsAsNumericFunction.SetRCommand("as.numeric")
        clsAsNumericFunction.AddParameter("area", ucrReceiverArea.GetVariableNames(False), bIncludeArgumentName:=False)

        clsGeomTreemapTextAesFunction.SetPackageName("ggplot2")
        clsGeomTreemapTextAesFunction.SetRCommand("aes")

        clsGeomTextWordcloudAesFunction.SetPackageName("ggplot2")
        clsGeomTextWordcloudAesFunction.SetRCommand("aes")

        clsGeomTextWordcloudFunction.SetPackageName("ggwordcloud")
        clsGeomTextWordcloudFunction.SetRCommand("geom_text_wordcloud")

        clsScaleSizeAreaFunction.SetPackageName("ggplot2")
        clsScaleSizeAreaFunction.SetRCommand("scale_size_area")

        clsFacetFunction.SetPackageName("ggplot2")
        clsFacetFunction.AddParameter("facets", clsRFunctionParameter:=clsRowVarsFunction, iPosition:=0)

        clsRowVarsFunction.SetPackageName("ggplot2")
        clsRowVarsFunction.SetRCommand("vars")

        clsColVarsFunction.SetPackageName("ggplot2")
        clsColVarsFunction.SetRCommand("vars")

        clsPipeOperator.SetOperation("%>%")
        SetPipeAssignTo()

        clsGroupByFunction.SetPackageName("dplyr")
        clsGroupByFunction.SetRCommand("group_by")

        clsVennGetColumnsFunction.SetRCommand(frmMain.clsRLink.strInstatDataObject & "$get_columns_from_data")
        clsVennGetColumnsFunction.AddParameter("force_as_data_frame", "TRUE", iPosition:=2)

        clsVennColNamesFunction.SetRCommand("c")

        clsVennIsCharacterFunction.SetRCommand("is.character")
        clsVennIsCharacterFunction.AddParameter("x", "x", bIncludeArgumentName:=False, iPosition:=0)

        clsVennIsNaFunction.SetRCommand("is.na")
        clsVennIsNaFunction.AddParameter("x", "x", bIncludeArgumentName:=False, iPosition:=0)

        clsVennNotNaFunction.SetRCommand("!")
        clsVennNotNaFunction.AddParameter("x", clsRFunctionParameter:=clsVennIsNaFunction, bIncludeArgumentName:=False, iPosition:=0)

        clsVennTrimwsFunction.SetRCommand("trimws")
        clsVennTrimwsFunction.AddParameter("x", "x", bIncludeArgumentName:=False, iPosition:=0)

        clsVennNotEmptyOperator.SetOperation("!=")
        clsVennNotEmptyOperator.AddParameter("left", clsRFunctionParameter:=clsVennTrimwsFunction, iPosition:=0)
        clsVennNotEmptyOperator.AddParameter("right", Chr(34) & Chr(34), iPosition:=1)
        clsVennNotEmptyOperator.bBrackets = False

        clsVennCharAndOperator1.SetOperation("&")
        clsVennCharAndOperator1.AddParameter("left", clsRFunctionParameter:=clsVennIsCharacterFunction, iPosition:=0)
        clsVennCharAndOperator1.AddParameter("right", clsRFunctionParameter:=clsVennNotNaFunction, iPosition:=1)
        clsVennCharAndOperator1.bBrackets = False

        clsVennCharAndOperator2.SetOperation("&")
        clsVennCharAndOperator2.AddParameter("left", clsROperatorParameter:=clsVennCharAndOperator1, iPosition:=0)
        clsVennCharAndOperator2.AddParameter("right", clsROperatorParameter:=clsVennNotEmptyOperator, iPosition:=1)

        clsVennNotCharacterFunction.SetRCommand("!")
        clsVennNotCharacterFunction.AddParameter("x", clsRFunctionParameter:=clsVennIsCharacterFunction, bIncludeArgumentName:=False, iPosition:=0)

        clsVennAsCharacterFunction.SetRCommand("as.character")
        clsVennAsCharacterFunction.AddParameter("x", "x", bIncludeArgumentName:=False, iPosition:=0)

        clsVennLevelsVectorFunction.SetRCommand("c")
        SetVennLevels()

        clsVennLevelsFunc.SetRCommand(frmMain.clsRLink.strInstatDataObject & "$get_column_factor_levels")

        clsVennInOperator.SetOperation("%in%")
        clsVennInOperator.AddParameter("left", clsRFunctionParameter:=clsVennAsCharacterFunction, iPosition:=0)
        clsVennInOperator.AddParameter("right", clsRFunctionParameter:=clsVennLevelsVectorFunction, iPosition:=1)
        clsVennInOperator.bBrackets = False

        clsVennFactorAndOperator.SetOperation("&")
        clsVennFactorAndOperator.AddParameter("left", clsRFunctionParameter:=clsVennNotCharacterFunction, iPosition:=0)
        clsVennFactorAndOperator.AddParameter("right", clsROperatorParameter:=clsVennInOperator, iPosition:=1)

        clsVennOrOperator.SetOperation("|")
        clsVennOrOperator.AddParameter("left", clsROperatorParameter:=clsVennCharAndOperator2, iPosition:=0)
        clsVennOrOperator.AddParameter("right", clsROperatorParameter:=clsVennFactorAndOperator, iPosition:=1)
        clsVennOrOperator.bBrackets = False

        clsVennCharValuesAsCharFunc.SetRCommand("as.character")
        clsVennCharValuesAsCharFunc.AddParameter("x", "x", bIncludeArgumentName:=False, iPosition:=0)

        clsVennCharValuesIsNaFunc.SetRCommand("is.na")
        clsVennCharValuesIsNaFunc.AddParameter("x", clsRFunctionParameter:=clsVennCharValuesAsCharFunc, bIncludeArgumentName:=False, iPosition:=0)

        clsVennCharValuesNotNaFunc.SetRCommand("!")
        clsVennCharValuesNotNaFunc.AddParameter("x", clsRFunctionParameter:=clsVennCharValuesIsNaFunc, bIncludeArgumentName:=False, iPosition:=0)

        clsVennCharValuesTrimwsFunc.SetRCommand("trimws")
        clsVennCharValuesTrimwsFunc.AddParameter("x", clsRFunctionParameter:=clsVennCharValuesAsCharFunc, bIncludeArgumentName:=False, iPosition:=0)

        clsVennCharValuesNotEmptyOp.SetOperation("!=")
        clsVennCharValuesNotEmptyOp.AddParameter("left", clsRFunctionParameter:=clsVennCharValuesTrimwsFunc, bIncludeArgumentName:=False, iPosition:=0)
        clsVennCharValuesNotEmptyOp.AddParameter("right", Chr(34) & Chr(34), bIncludeArgumentName:=False, iPosition:=1)
        clsVennCharValuesNotEmptyOp.bBrackets = False

        clsVennCharValuesAndOp.SetOperation("&")
        clsVennCharValuesAndOp.AddParameter("left", clsRFunctionParameter:=clsVennCharValuesNotNaFunc, bIncludeArgumentName:=False, iPosition:=0)
        clsVennCharValuesAndOp.AddParameter("right", clsROperatorParameter:=clsVennCharValuesNotEmptyOp, bIncludeArgumentName:=False, iPosition:=1)
        clsVennCharValuesAndOp.bBrackets = False

        clsVennAnonymousFunction.SetRCommand("function(x)")
        clsVennAnonymousFunction.AddParameter("body", clsROperatorParameter:=clsVennOrOperator, bIncludeArgumentName:=False, iPosition:=0)

        clsVennLapplyFunction.SetRCommand("lapply")
        clsVennLapplyFunction.AddParameter("FUN", clsRFunctionParameter:=clsVennAnonymousFunction, bIncludeArgumentName:=False, iPosition:=1)
        clsVennLapplyFunction.AddParameter("X", clsRFunctionParameter:=clsVennGetColumnsFunction, bIncludeArgumentName:=False, iPosition:=0)

        clsVennAsDataFrameFunction.SetRCommand("as.data.frame")
        clsVennAsDataFrameFunction.AddParameter("x", clsRFunctionParameter:=clsVennLapplyFunction, bIncludeArgumentName:=False, iPosition:=0)

        clsVennFillColorFunction.SetPackageName("RColorBrewer")
        clsVennFillColorFunction.SetRCommand("brewer.pal")
        clsVennFillColorFunction.AddParameter("n", "5", bIncludeArgumentName:=False, iPosition:=0)
        clsVennFillColorFunction.AddParameter("name", Chr(34) & "Set1" & Chr(34), bIncludeArgumentName:=False, iPosition:=1)

        clsGgvennFunction.SetPackageName(strGgvenn)
        clsGgvennFunction.SetRCommand(strGgvenn)
        clsGgvennFunction.AddParameter("data", clsRFunctionParameter:=clsVennAsDataFrameFunction, iPosition:=0)
        clsGgvennFunction.AddParameter("show_counts", "TRUE", iPosition:=1)
        clsGgvennFunction.AddParameter("show_percentage", "TRUE", iPosition:=2)
        clsGgvennFunction.AddParameter("digits", "0", iPosition:=3)
        clsGgvennFunction.AddParameter("show_set_totals", Chr(34) & "c" & Chr(34), iPosition:=4)
        clsGgvennFunction.AddParameter(strShowOutsideParam, Chr(34) & "none" & Chr(34), iPosition:=5)
        clsGgvennFunction.AddParameter("fill_color", clsRFunctionParameter:=clsVennFillColorFunction, iPosition:=6)
        clsGgvennFunction.AddParameter("fill_alpha", "0.5", iPosition:=7)
        clsGgvennFunction.AddParameter("stroke_size", "0.8", iPosition:=8)
        clsGgvennFunction.AddParameter("set_name_size", "5", iPosition:=9)
        clsGgvennFunction.AddParameter("text_size", "4", iPosition:=10)

        clsVennSelectFunction.SetPackageName("dplyr")
        clsVennSelectFunction.SetRCommand("select")
        clsVennSelectFunction.AddParameter("data", "d", bIncludeArgumentName:=False, iPosition:=0)

        clsVennDataDollarOperator.SetOperation("$")
        clsVennDataDollarOperator.bSpaceAroundOperation = False
        clsVennDataDollarOperator.bBrackets = False

        clsVennSplitFunction.SetRCommand("split")
        clsVennSplitFunction.AddParameter("x", clsRFunctionParameter:=clsVennGetColumnsFunction, bIncludeArgumentName:=False, iPosition:=0)
        clsVennSplitFunction.AddParameter("f", clsROperatorParameter:=clsVennDataDollarOperator, bIncludeArgumentName:=False, iPosition:=1)
        clsVennSplitFunction.AddParameter("drop", "TRUE", iPosition:=2)

        clsVennFacetDollarOperator.SetOperation("$")
        clsVennFacetDollarOperator.AddParameter("left", "d", iPosition:=0)
        clsVennFacetDollarOperator.bSpaceAroundOperation = False
        clsVennFacetDollarOperator.bBrackets = False

        clsVennUniqueFunction.SetRCommand("unique")
        clsVennUniqueFunction.AddParameter("x", clsROperatorParameter:=clsVennFacetDollarOperator, bIncludeArgumentName:=False, iPosition:=0)

        clsVennGgtitleFunction.SetPackageName("ggplot2")
        clsVennGgtitleFunction.SetRCommand("ggtitle")
        clsVennGgtitleFunction.AddParameter("label", clsRFunctionParameter:=clsVennUniqueFunction, bIncludeArgumentName:=False, iPosition:=0)

        clsVennElementTextFunction.SetPackageName("ggplot2")
        clsVennElementTextFunction.SetRCommand("element_text")
        clsVennElementTextFunction.AddParameter("hjust", "0.5", iPosition:=0)
        clsVennElementTextFunction.AddParameter("face", Chr(34) & "bold" & Chr(34), iPosition:=1)
        clsVennElementTextFunction.AddParameter("size", "14", iPosition:=2)

        clsVennFacetThemeFunction.SetPackageName("ggplot2")
        clsVennFacetThemeFunction.SetRCommand("theme")
        clsVennFacetThemeFunction.AddParameter("plot.title", clsRFunctionParameter:=clsVennElementTextFunction, iPosition:=0)

        clsVennFacetPlotOperator.SetOperation("+")
        clsVennFacetPlotOperator.AddParameter("ggvenn", clsRFunctionParameter:=clsGgvennFunction, iPosition:=0)
        clsVennFacetPlotOperator.AddParameter("ggtitle", clsRFunctionParameter:=clsVennGgtitleFunction, iPosition:=1)
        clsVennFacetPlotOperator.AddParameter("theme", clsRFunctionParameter:=clsVennFacetThemeFunction, iPosition:=2)
        clsVennFacetPlotOperator.bBrackets = False

        clsVennFacetAnonFunction.SetRCommand("function(d)")
        clsVennFacetAnonFunction.AddParameter("body", clsROperatorParameter:=clsVennFacetPlotOperator, bIncludeArgumentName:=False, iPosition:=0)

        clsVennFacetLapplyFunction.SetRCommand("lapply")
        clsVennFacetLapplyFunction.AddParameter("X", clsRFunctionParameter:=clsVennSplitFunction, bIncludeArgumentName:=False, iPosition:=0)
        clsVennFacetLapplyFunction.AddParameter("FUN", clsRFunctionParameter:=clsVennFacetAnonFunction, bIncludeArgumentName:=False, iPosition:=1)

        clsVennPatchworkFunction.SetPackageName(strPatchwork)
        clsVennPatchworkFunction.SetRCommand(strWrapPlots)
        clsVennPatchworkFunction.AddParameter("plots", clsRFunctionParameter:=clsVennFacetLapplyFunction, bIncludeArgumentName:=False, iPosition:=0)

        clsLabsFunction = GgplotDefaults.clsDefaultLabs.Clone()
        clsXlabFunction = GgplotDefaults.clsXlabTitleFunction.Clone()
        clsYlabFunction = GgplotDefaults.clsYlabTitleFunction.Clone()
        clsXScalecontinuousFunction = GgplotDefaults.clsXScalecontinuousFunction.Clone()
        clsYScalecontinuousFunction = GgplotDefaults.clsYScalecontinuousFunction.Clone
        clsRFacetFunction = GgplotDefaults.clsFacetFunction.Clone()
        clsBaseOperator.AddParameter(GgplotDefaults.clsDefaultThemeParameter.Clone())
        clsCoordPolarStartOperator = GgplotDefaults.clsCoordPolarStartOperator.Clone()
        clsCoordPolarFunction = GgplotDefaults.clsCoordPolarFunction.Clone()
        clsXScaleDateFunction = GgplotDefaults.clsXScaleDateFunction.Clone()
        clsYScaleDateFunction = GgplotDefaults.clsYScaleDateFunction.Clone()
        clsThemeFuction = GgplotDefaults.clsDefaultThemeFunction.Clone
        clsThemeFunction = GgplotDefaults.clsDefaultThemeFunction.Clone()
        dctThemeFunctions = New Dictionary(Of String, RFunction)(GgplotDefaults.dctThemeFunctions)
        clsLocalRaesFunction = GgplotDefaults.clsAesFunction.Clone()
        clsScaleFillViridisFunction = GgplotDefaults.clsScaleFillViridisFunction
        clsScaleColourViridisFunction = GgplotDefaults.clsScaleColorViridisFunction
        clsAnnotateFunction = GgplotDefaults.clsAnnotateFunction
        clsScaleColourViridisFunction.AddParameter("discrete", "TRUE", iPosition:=5)
        clsScaleFillViridisFunction.AddParameter("discrete", "TRUE", iPosition:=5)

        clsBaseOperator.SetAssignTo("last_graph", strTempDataframe:=ucrBarChartSelector.ucrAvailableDataFrames.cboAvailableDataFrames.Text, strTempGraph:="last_graph")
        ucrBase.clsRsyntax.SetBaseROperator(clsBaseOperator)
        HideShowWidth()
        EnableDisablesOptions()
    End Sub

    Private Sub SetRCodeForControls(bReset As Boolean)
        ucrReceiverByFactor.AddAdditionalCodeParameterPair(clsIsEqualToOperator1, New RParameter("left", 0), iAdditionalPairNo:=1)
        ucrReceiverByFactor.AddAdditionalCodeParameterPair(clsIsEqualToOperator2, New RParameter("left", 0), iAdditionalPairNo:=2)
        ucrReceiverByFactor.AddAdditionalCodeParameterPair(clsLevelsFunction, New RParameter("x", 0), iAdditionalPairNo:=3)
        ucrReceiverByFactor.AddAdditionalCodeParameterPair(clsReorderFunctionValue, New RParameter("x", 0), iAdditionalPairNo:=4)
        ucrReceiverX.AddAdditionalCodeParameterPair(clsReorderFunction, New RParameter("x", 0), iAdditionalPairNo:=1)
        ucrInputLayout.AddAdditionalCodeParameterPair(clsGeomTreemapTextFunction, New RParameter("layout", 1), iAdditionalPairNo:=1)

        ucrSaveBar.SetRCode(clsBaseOperator, bReset)
        ucrBarChartSelector.SetRCode(clsRggplotFunction, bReset)
        ucrChkPolarCoordinates.SetRCode(clsPolarCoordFunction, bReset)
        ucrChkFlipCoordinates.SetRCode(clsBaseOperator, bReset)
        ucrChkBacktoback.SetRCode(clsScaleYSymmetricFunction, bReset)
        ucrChkReorderValue.SetRCode(clsReorderFunctionValue, bReset)
        ucrInputBarChartPositions.SetRCode(clsRgeomBarFunction, bReset)
        ucrInputLabelColour.SetRCode(clsGeomTextFunction, bReset)
        ucrChkAddLabelsText.SetRCode(clsBaseOperator, bReset)
        ucrInputLabelPosition.SetRCode(clsGeomTextFunction, bReset)
        ucrInputLabelSize.SetRCode(clsGeomTextFunction, bReset)
        ucrNudLollipopSize.SetRCode(clsGeomLollipopFunction, bReset)
        ucrChkLollipop.SetRCode(clsBaseOperator, bReset)
        ucrReceiverArea.SetRCode(clsAsNumericFunction, bReset)
        ucrReceiverFill.SetRCode(clsGeomTreemapAesFunction, bReset)
        ucrReceiverLabel.SetRCode(clsGeomTreemapTextAesFunction, bReset)
        ucrInputLayout.SetRCode(clsGeomTreemapFunction, bReset)
        ucrInputStart.SetRCode(clsGeomTreemapFunction, bReset)
        ucrInputPlace.SetRCode(clsGeomTreemapTextFunction, bReset)
        ucrReceiverWordcloudLabel.SetRCode(clsGeomTextWordcloudAesFunction, bReset)
        ucrReceiverWordcloudSize.SetRCode(clsGeomTextWordcloudAesFunction, bReset)
        ucrReceiverWordcloudColor.SetRCode(clsGeomTextWordcloudAesFunction, bReset)
        ucrReceiverWordcloudAngle.SetRCode(clsGeomTextWordcloudAesFunction, bReset)
        ucrChkAddLabelsTreemap.SetRCode(clsBaseOperator, bReset)
        ucrNudMaxSize.SetRCode(clsScaleSizeAreaFunction, bReset)
        ucrChkReorderFrequency.SetRCode(clsDummyFunction, bReset)
        ucrChkLegend.SetRCode(clsThemeFunction, bReset, bCloneIfNeeded:=True)
        ucrInputLegendPosition.SetRCode(clsThemeFunction, bReset, bCloneIfNeeded:=True)
        ucrInputWidth.SetRCode(clsRgeomBarFunction, bReset)
        ucr1stFactorReceiver.SetRCode(clsRowVarsFunction, bReset)

        ucrReceiverVenn.SetRCode(clsVennReceiverFunction, bReset)
        ucrChkVennCounts.SetRCode(clsGgvennFunction, bReset)
        ucrChkVennPercentages.SetRCode(clsGgvennFunction, bReset)
        ucrInputVennShowOutside.SetRCode(clsGgvennFunction, bReset)
        ucrNudVennDecimals.SetRCode(clsGgvennFunction, bReset)
        ucrInputVennPalette.SetRCode(clsVennFillColorFunction, bReset)
        ucrNudAlpha.SetRCode(clsGgvennFunction, bReset)

        If bReset Then
            ucrChkStart.SetRCode(clsGeomTreemapFunction, bReset)
            ucrChkLayout.SetRCode(clsGeomTreemapFunction, bReset)
            ucrChkIncreaseSize.SetRCode(clsScaleSizeAreaFunction, bReset)
            ucrChkBinWidth.SetRCode(clsRgeomBarFunction, bReset)
            ucrChkVennShowOutside.SetRCode(clsDummyFunction, bReset)
            ucrChkVennDecimals.SetRCode(clsDummyFunction, bReset)
        End If
        HideShowWidth()
        AddRemoveCountLabel()
    End Sub

    Private Sub TestOkEnabled()
        Dim bEnableOk As Boolean = False
        If rdoFrequency.Checked Then
            bEnableOk = Not ucrVariablesAsFactorForBarChart.IsEmpty OrElse Not ucrReceiverByFactor.IsEmpty
        ElseIf rdoValue.Checked Then
            bEnableOk = Not ucrVariablesAsFactorForBarChart.IsEmpty OrElse Not ucrReceiverX.IsEmpty OrElse Not ucrReceiverByFactor.IsEmpty
        ElseIf rdoTreeMap.Checked Then
            bEnableOk = Not ucrReceiverArea.IsEmpty AndAlso Not ucrReceiverFill.IsEmpty
        ElseIf rdoWordCloud.Checked Then
            bEnableOk = Not ucrReceiverWordcloudLabel.IsEmpty AndAlso Not ucrReceiverWordcloudSize.IsEmpty
        ElseIf rdoVennDiagram.Checked Then
            Dim bHasDistinctFacet As Boolean = True
            If IsVennFaceted() Then
                bHasDistinctFacet = Not ucrReceiverVenn.GetVariableNamesAsList().Contains(ucr1stFactorReceiver.GetVariableNames(False))
            End If
            bEnableOk = ucrReceiverVenn.Count() >= 2 AndAlso bHasDistinctFacet
        End If
        ucrBase.OKEnabled(ucrSaveBar.IsComplete AndAlso bEnableOk)
    End Sub

    Private Sub ucrBase_ClickReset(sender As Object, e As EventArgs) Handles ucrBase.ClickReset
        SetDefaults()
        SetRCodeForControls(True)
        TestOkEnabled()
    End Sub

    Private Sub AddRemoveTheme()
        If clsThemeFunction.iParameterCount > 0 Then
            clsBaseOperator.AddParameter("theme", clsRFunctionParameter:=clsThemeFunction, iPosition:=15)
        Else
            clsBaseOperator.RemoveParameterByName("theme")
        End If
    End Sub

    Private Sub ucrChkLegend_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrChkLegend.ControlValueChanged, ucrInputLegendPosition.ControlValueChanged
        AddRemoveTheme()
    End Sub

    Private Sub openSdgLayerOptions(clsNewGeomFunc As RFunction, clsNewAesFunction As RFunction)
        sdgLayerOptions.SetupLayer(clsNewGgPlot:=clsRggplotFunction, clsNewGeomFunc:=clsNewGeomFunc,
                                   clsNewGlobalAesFunc:=clsNewAesFunction, clsNewLocalAes:=clsLocalRaesFunction,
                                   bFixGeom:=True, ucrNewBaseSelector:=ucrBarChartSelector,
                                   bApplyAesGlobally:=True, bReset:=bResetLineLayerSubdialog)
        sdgLayerOptions.ShowDialog()
        bResetLineLayerSubdialog = False
        'Coming from the sdgLayerOptions, clsRaesFunction and others have been modified. 
        '  One then needs to display these modifications on the dlgScatteredPlot.
        Try
            'The aesthetics parameters on the main dialog are repopulated as required.
            For Each clsParam In clsNewAesFunction.clsParameters
                If clsParam.strArgumentName = "x" Then
                    If clsParam.strArgumentValue = Chr(34) & Chr(34) Then
                        ucrReceiverX.Clear()
                    Else
                        'ucrReceiverX.Add(clsParam.strArgumentValue)
                    End If
                ElseIf clsParam.strArgumentName = "y" AndAlso (clsParam.strArgumentValue <> "value" OrElse ucrVariablesAsFactorForBarChart.bSingleVariable) Then
                    If clsParam.strArgumentValue = Chr(34) & Chr(34) Then
                        ucrVariablesAsFactorForBarChart.Clear()
                    Else
                        ucrReceiverWordcloudSize.Add(clsParam.strArgumentValue)
                    End If
                ElseIf clsParam.strArgumentName = "colour" Then
                    ucrReceiverByFactor.Add(clsParam.strArgumentValue)
                End If
            Next
        Catch ex As Exception
            MsgBoxTranslate(ex.Message)
        End Try
        SetGeomTextOptions()
        TestOkEnabled()
    End Sub

    Private Sub cmdOptions_Click(sender As Object, e As EventArgs) Handles cmdOptions.Click, toolStripMenuItemPlotOptions.Click
        Dim clsTempGlobalAesFunction As New RFunction
        If rdoValue.Checked OrElse rdoFrequency.Checked Then
            clsTempGlobalAesFunction = If(ucrChkPolarCoordinates.Checked, clsPieAesFunction, clsBarAesFunction)
        End If
        sdgPlots.SetRCode(clsNewOperator:=ucrBase.clsRsyntax.clsBaseOperator, clsNewYScalecontinuousFunction:=clsYScalecontinuousFunction, clsNewXScalecontinuousFunction:=clsXScalecontinuousFunction,
                                clsNewXLabsTitleFunction:=clsXlabFunction, clsNewYLabTitleFunction:=clsYlabFunction, clsNewLabsFunction:=clsLabsFunction, clsNewFacetFunction:=clsFacetFunction,
                                clsNewThemeFunction:=clsThemeFuction, dctNewThemeFunctions:=dctThemeFunctions, clsNewGlobalAesFunction:=clsTempGlobalAesFunction, ucrNewBaseSelector:=ucrBarChartSelector,
                                clsNewCoordPolarFunction:=clsCoordPolarFunction, clsNewCoordPolarStartOperator:=clsCoordPolarStartOperator, clsNewXScaleDateFunction:=clsXScaleDateFunction, clsNewAnnotateFunction:=clsAnnotateFunction,
                                clsNewScaleFillViridisFunction:=clsScaleFillViridisFunction, clsNewScaleColourViridisFunction:=clsScaleColourViridisFunction, clsNewYScaleDateFunction:=clsYScaleDateFunction,
                                clsNewRowVarsFunction:=clsRowVarsFunction, clsNewColVarsFunction:=clsColVarsFunction,
                                strMainDialogGeomParameterNames:=strGeomParameterNames, bReset:=bResetSubdialog)
        sdgPlots.ShowDialog()
        bNotSubdialogue = False
        If Not sdgPlots.ucr1stFactorReceiver.IsEmpty() AndAlso Not sdgPlots.ucr2ndFactorReceiver.IsEmpty() Then
            If clsFacetFunction.ContainsParameter("margins") Then
                ucrInputStation.SetName(strFacetRowAndColAll)
            Else
                ucrInputStation.SetName(strFacetRowAndCol)
            End If
        ElseIf clsFacetFunction.strRCommand = "facet_grid" Then

            If clsFacetFunction.ContainsParameter("rows") Then
                If clsFacetFunction.ContainsParameter("margins") Then
                    ucrInputStation.SetName(strFacetRowAll)
                Else
                    ucrInputStation.SetName(strFacetRow)
                End If

            ElseIf clsFacetFunction.ContainsParameter("cols") Then
                If clsFacetFunction.ContainsParameter("margins") Then
                    ucrInputStation.SetName(strFacetColAll)
                Else
                    ucrInputStation.SetName(strFacetCol)
                End If
            End If

        Else
            ucrInputStation.SetName(strFacetWrap)
        End If
        ' Update facet_wrap direction ("dir") from Plot Options.
        sdgPlots.SetFacetWrapDirection()
        bNotSubdialogue = True
        bResetSubdialog = False
    End Sub

    Private Sub toolStripMenuItemBarchartOptions_Click(sender As Object, e As EventArgs) Handles toolStripMenuItemBarchartOptions.Click
        openSdgLayerOptions(clsRgeomBarFunction1, clsBarAesFunction)
    End Sub

    Private Sub toolStripMenuItemLollipopOptions_Click(sender As Object, e As EventArgs) Handles toolStripMenuItemLollipopOptions.Click
        openSdgLayerOptions(clsGeomLollipopFunction, clsGeomLollipopAesFunction)
    End Sub

    Private Sub toolStripMenuItemTreemapOptions_Click(sender As Object, e As EventArgs) Handles toolStripMenuItemTreemapOptions.Click
        openSdgLayerOptions(clsGeomTreemapFunction, clsGeomTreemapAesFunction)
    End Sub

    Private Sub toolStripMenuItemWordcloudOptions_Click(sender As Object, e As EventArgs) Handles toolStripMenuItemWordcloudOptions.Click
        openSdgLayerOptions(clsGeomTextWordcloudFunction, clsGeomTextWordcloudAesFunction)
    End Sub

    Private Sub toolStripMenuItemTreemapTextOptions_Click(sender As Object, e As EventArgs) Handles toolStripMenuItemTreemapTextOptionsOptions.Click
        openSdgLayerOptions(clsGeomTreemapTextFunction, clsGeomTreemapTextAesFunction)
    End Sub

    Private Sub toolStripMenuItemPointOptions_Click(sender As Object, e As EventArgs) Handles toolStripMenuItemTextOptions.Click
        openSdgLayerOptions(clsGeomTextFunction, clsTextAesFunction)
    End Sub

    Private Sub EnableDisablesOptions()
        cmdOptions.Enabled = Not rdoVennDiagram.Checked
        toolStripMenuItemBarchartOptions.Enabled = rdoFrequency.Checked OrElse rdoValue.Checked
        toolStripMenuItemTextOptions.Enabled = ucrChkAddLabelsText.Checked AndAlso (rdoValue.Checked OrElse rdoFrequency.Checked)
        toolStripMenuItemTreemapTextOptionsOptions.Enabled = ucrChkAddLabelsTreemap.Checked AndAlso rdoTreeMap.Checked
        toolStripMenuItemWordcloudOptions.Enabled = rdoWordCloud.Checked
        toolStripMenuItemTreemapOptions.Enabled = rdoTreeMap.Checked
        toolStripMenuItemLollipopOptions.Enabled = ucrChkLollipop.Checked AndAlso rdoValue.Checked
    End Sub

    Private Sub SetDialogOptions()
        If Not rdoVennDiagram.Checked Then
            clsBaseOperator.RemoveParameterByName(strGgvenn)
            clsBaseOperator.RemoveParameterByName(strPatchwork)
            If Not clsBaseOperator.ContainsParameter(GgplotDefaults.clsDefaultThemeParameter.strArgumentName) Then
                clsBaseOperator.AddParameter(GgplotDefaults.clsDefaultThemeParameter.Clone())
            End If
            AddRemoveFacets()
        End If
        If rdoValue.Checked Or rdoFrequency.Checked Then
            clsBaseOperator.AddParameter("ggplot", clsRFunctionParameter:=clsRggplotFunction, iPosition:=0)
            clsRggplotFunction.AddParameter("mapping", clsRFunctionParameter:=clsBarAesFunction, iPosition:=1)
            clsRgeomBarFunction.RemoveParameterByName("width")
            clsBaseOperator.RemoveParameterByName("geom_col")
            If Not ucrSaveBar.bUserTyped Then
                ucrSaveBar.SetPrefix(strBarPlot)
            End If
            ucrVariablesAsFactorForBarChart.RemoveIncludedMetadataProperty("class")
            ucrVariablesAsFactorForBarChart.strSelectorHeading = "Variables"
            ucrInputBarChartPositions.Visible = Not ucrReceiverByFactor.IsEmpty()
        ElseIf rdoTreeMap.Checked Then
            clsBaseOperator.AddParameter("ggplot", clsRFunctionParameter:=clsRggplotFunction, iPosition:=0)
            clsRggplotFunction.AddParameter("mapping", clsRFunctionParameter:=clsGeomTreemapAesFunction, iPosition:=1)
        ElseIf rdoWordCloud.Checked Then
            clsBaseOperator.AddParameter("ggplot", clsRFunctionParameter:=clsRggplotFunction, iPosition:=0)
            clsRggplotFunction.AddParameter("mapping", clsRFunctionParameter:=clsGeomTextWordcloudAesFunction, iPosition:=1)
        ElseIf rdoVennDiagram.Checked Then
            clsBaseOperator.RemoveParameterByName(GgplotDefaults.clsDefaultThemeParameter.strArgumentName)
            If Not ucrSaveBar.bUserTyped Then
                ucrSaveBar.SetPrefix(strVennPlot)
            End If
        End If
        ucrChkLollipop.Enabled = If(rdoValue.Checked, True, False)
    End Sub

    Private Sub ShowHideControl()
        If rdoFrequency.Checked Then
            ucrInputAddReorder.Visible = ucrVariablesAsFactorForBarChart.bSingleVariable AndAlso Not ucrReceiverByFactor.IsEmpty()
        ElseIf rdoValue.Checked Then
            ucrChkReorderValue.Visible = ucrVariablesAsFactorForBarChart.bSingleVariable
            ucrInputAddReorder.Visible = ucrVariablesAsFactorForBarChart.bSingleVariable AndAlso Not ucrReceiverByFactor.IsEmpty()
        End If
    End Sub

    Private Function IsVennFaceted() As Boolean
        Return rdoVennDiagram.Checked AndAlso Not ucr1stFactorReceiver.IsEmpty AndAlso ucrInputStation.GetText() <> strNone
    End Function

    Private Sub SetFacetStationItems()
        Dim arrItems As String() = If(rdoVennDiagram.Checked, arrVennFacetOptions, arrFacetOptions)
        If ucrInputStation.cboInput.Items.Count <> arrItems.Length Then
            Dim strSelected As String = ucrInputStation.GetText()
            bUpdateComboOptions = False
            Try
                ucrInputStation.SetItems(arrItems)
                ucrInputStation.SetName(If(arrItems.Contains(strSelected), strSelected, strFacetWrap))
            Finally
                bUpdateComboOptions = True
            End Try
        End If
    End Sub

    Private Sub SetVennLevels(Optional strLevel As String = "")
        Dim bUseDefaultLevels As Boolean = String.IsNullOrEmpty(strLevel) OrElse strLevel = strVennTextVsNA
        Dim arrLevels As String() = If(bUseDefaultLevels, arrVennTrueLevels, {strLevel})
        clsVennLevelsVectorFunction.ClearParameters()
        For i As Integer = 0 To arrLevels.Length - 1
            clsVennLevelsVectorFunction.AddParameter(i.ToString(), Chr(34) & arrLevels(i) & Chr(34), bIncludeArgumentName:=False, iPosition:=i)
        Next
    End Sub

    Private Sub UpdateVennDataName()
        Dim strDataName As String = ucrBarChartSelector.ucrAvailableDataFrames.cboAvailableDataFrames.Text
        If Not String.IsNullOrEmpty(strDataName) Then
            clsVennGetColumnsFunction.AddParameter(strDataNameParam, Chr(34) & strDataName & Chr(34), iPosition:=0)
            clsVennGetColumnsFunction.SetAssignTo(strDataName)
            clsVennDataDollarOperator.AddParameter("left", strDataName, iPosition:=0)
        Else
            clsVennGetColumnsFunction.RemoveParameterByName(strDataNameParam)
            clsVennGetColumnsFunction.RemoveAssignTo()
            clsVennDataDollarOperator.RemoveParameterByName("left")
        End If
    End Sub

    Private Sub UpdateVennColumnNames()
        Dim lstColumns As List(Of String) = ucrReceiverVenn.GetVariableNamesAsList()
        Dim strFacetVar As String = ucr1stFactorReceiver.GetVariableNames(False)
        clsVennColNamesFunction.ClearParameters()
        For i As Integer = 0 To lstColumns.Count - 1
            clsVennColNamesFunction.AddParameter(i.ToString(), Chr(34) & lstColumns(i) & Chr(34), bIncludeArgumentName:=False, iPosition:=i)
        Next
        If IsVennFaceted() AndAlso Not String.IsNullOrEmpty(strFacetVar) AndAlso Not lstColumns.Contains(strFacetVar) Then
            clsVennColNamesFunction.AddParameter(lstColumns.Count.ToString(), Chr(34) & strFacetVar & Chr(34), bIncludeArgumentName:=False, iPosition:=lstColumns.Count)
        End If
        clsVennGetColumnsFunction.AddParameter(strColNamesParam, clsRFunctionParameter:=clsVennColNamesFunction, iPosition:=1)
    End Sub

    Private Sub UpdateVennParameters()
        UpdateVennDataName()
        UpdateVennColumnNames()
        SetVennLevels(ucrInputVennFactorLevel.GetText())
        SetVennColumnTest()
        If IsVennFaceted() Then
            Dim strFacetVar As String = ucr1stFactorReceiver.GetVariableNames(False)
            clsVennSelectFunction.AddParameter("col", "-" & strFacetVar, bIncludeArgumentName:=False, iPosition:=1)
            clsVennDataDollarOperator.AddParameter("right", strFacetVar, iPosition:=1)
            clsVennFacetDollarOperator.AddParameter("right", strFacetVar, iPosition:=1)
            clsVennLapplyFunction.AddParameter("X", clsRFunctionParameter:=clsVennSelectFunction, bIncludeArgumentName:=False, iPosition:=0)
            Select Case ucrInputStation.GetText()
                Case strFacetRow, strFacetRowAll
                    clsVennPatchworkFunction.AddParameter("ncol", "1", iPosition:=1)
                    clsVennPatchworkFunction.RemoveParameterByName("nrow")
                Case strFacetCol, strFacetColAll
                    clsVennPatchworkFunction.AddParameter("nrow", "1", iPosition:=1)
                    clsVennPatchworkFunction.RemoveParameterByName("ncol")
                Case Else
                    clsVennPatchworkFunction.RemoveParameterByName("ncol")
                    clsVennPatchworkFunction.RemoveParameterByName("nrow")
            End Select
        Else
            clsVennSelectFunction.RemoveParameterByName("col")
            clsVennLapplyFunction.AddParameter("X", clsRFunctionParameter:=clsVennGetColumnsFunction, bIncludeArgumentName:=False, iPosition:=0)
        End If
    End Sub

    Private Function GetVennFactorLevels(strDataName As String, strColumn As String) As String()
        If frmMain.clsRLink.GetDataType(strDataName, strColumn) = "logical" Then
            Return {"FALSE", "TRUE"}
        End If
        clsVennLevelsFunc.ClearParameters()
        clsVennLevelsFunc.AddParameter(strDataNameParam, Chr(34) & strDataName & Chr(34), iPosition:=0)
        clsVennLevelsFunc.AddParameter("col_name", Chr(34) & strColumn & Chr(34), iPosition:=1)
        Dim expLevels As SymbolicExpression = frmMain.clsRLink.RunInternalScriptGetValue(clsVennLevelsFunc.ToScript(), bSilent:=True)
        If expLevels Is Nothing OrElse expLevels.Type = Internals.SymbolicExpressionType.Null Then
            Return New String() {}
        End If
        Return expLevels.AsCharacter().ToArray()
    End Function

    Private Function GetVennCharacterValues(strDataName As String, strColumn As String) As String()
        Dim strEscapedData As String = strDataName.Replace("""", "\""").Replace("\", "\\")
        Dim strEscapedCol As String = strColumn.Replace("""", "\""").Replace("\", "\\")
        Dim strScript As String = "local({ vals <- trimws(as.character(" & frmMain.clsRLink.strInstatDataObject & "$get_columns_from_data(data_name = """ & strEscapedData & """, col_names = """ & strEscapedCol & """, force_as_data_frame = TRUE)[[1]])); vals <- vals[!is.na(vals) & vals != """"]; unique(vals) })"
        Dim expValues As SymbolicExpression = frmMain.clsRLink.RunInternalScriptGetValue(strScript, bSilent:=True)
        If expValues Is Nothing OrElse expValues.Type = Internals.SymbolicExpressionType.Null Then
            Return New String() {}
        End If
        Return expValues.AsCharacter().ToArray()
    End Function

    Private Sub PopulateVennFactorLevels()
        Dim strDataName As String = ucrBarChartSelector.ucrAvailableDataFrames.cboAvailableDataFrames.Text
        bPopulatingVennLevels = True
        Try
            ucrInputVennFactorLevel.cboInput.Items.Clear()
            If ucrReceiverVenn.Count() > 0 AndAlso Not String.IsNullOrEmpty(strDataName) Then
                Dim lstVars As List(Of String) = ucrReceiverVenn.GetVariableNamesAsList()
                Dim dctTypes As Dictionary(Of String, String) = lstVars.ToDictionary(Function(strCol) strCol, Function(strCol) frmMain.clsRLink.GetDataType(strDataName, strCol))
                Dim strNonCharVar As String = lstVars.FirstOrDefault(Function(strCol) dctTypes(strCol) <> strCharacterDataType)
                If Not String.IsNullOrEmpty(strNonCharVar) Then
                    Dim arrLevels As String() = GetVennFactorLevels(strDataName, strNonCharVar)
                    If arrLevels.Length > 0 Then
                        ucrInputVennFactorLevel.Enabled = True
                        ucrInputVennFactorLevel.SetItems(arrLevels)
                        ucrInputVennFactorLevel.SetName(GetVennLevelToSelect(arrLevels))
                    End If
                Else
                    Dim lstCharOptions As New List(Of String) From {strVennTextVsNA}
                    For Each strCol As String In lstVars
                        For Each strVal As String In GetVennCharacterValues(strDataName, strCol)
                            If Not lstCharOptions.Contains(strVal) Then
                                lstCharOptions.Add(strVal)
                            End If
                        Next
                    Next
                    Dim arrCharOptions As String() = lstCharOptions.ToArray()
                    ucrInputVennFactorLevel.SetItems(arrCharOptions)
                    ucrInputVennFactorLevel.SetName(GetVennCharacterLevelToSelect(arrCharOptions))
                    ucrInputVennFactorLevel.Enabled = True
                End If
            Else
                ucrInputVennFactorLevel.Enabled = True
            End If
        Finally
            bPopulatingVennLevels = False
        End Try
    End Sub

    'Keeps the user's chosen level 
    Private Function GetVennLevelToSelect(arrLevels As String()) As String
        If arrLevels.Contains(strVennFactorLevel) Then
            Return strVennFactorLevel
        End If
        Dim strTrueLevel As String = arrLevels.FirstOrDefault(Function(strLevel) arrVennTrueLevels.Contains(strLevel, StringComparer.OrdinalIgnoreCase))
        Return If(strTrueLevel, arrLevels(arrLevels.Length - 1))
    End Function

    Private Function GetVennCharacterLevelToSelect(arrOptions As String()) As String
        If Not String.IsNullOrEmpty(strVennFactorLevel) AndAlso strVennFactorLevel <> strVennTextVsNA AndAlso arrOptions.Contains(strVennFactorLevel) Then
            Return strVennFactorLevel
        End If
        Return strVennTextVsNA
    End Function

    Private Sub SetVennColumnTest()
        Dim strDataName As String = ucrBarChartSelector.ucrAvailableDataFrames.cboAvailableDataFrames.Text
        Dim lstColumns As List(Of String) = ucrReceiverVenn.GetVariableNamesAsList()
        If String.IsNullOrEmpty(strDataName) OrElse lstColumns.Count = 0 Then
            clsVennAnonymousFunction.AddParameter("body", clsROperatorParameter:=clsVennInOperator, bIncludeArgumentName:=False, iPosition:=0)
            Exit Sub
        End If
        Dim iCharacterCount As Integer = lstColumns.Where(Function(strCol) frmMain.clsRLink.GetDataType(strDataName, strCol) = strCharacterDataType).Count()
        If iCharacterCount = 0 Then
            clsVennAnonymousFunction.AddParameter("body", clsROperatorParameter:=clsVennInOperator, bIncludeArgumentName:=False, iPosition:=0)
        ElseIf iCharacterCount = lstColumns.Count Then
            Dim strSelectedLevel As String = ucrInputVennFactorLevel.GetText()
            If Not String.IsNullOrEmpty(strSelectedLevel) AndAlso strSelectedLevel <> strVennTextVsNA Then
                clsVennAnonymousFunction.AddParameter("body", clsROperatorParameter:=clsVennInOperator, bIncludeArgumentName:=False, iPosition:=0)
            Else
                clsVennAnonymousFunction.AddParameter("body", clsROperatorParameter:=clsVennCharValuesAndOp, bIncludeArgumentName:=False, iPosition:=0)
            End If
        Else
            clsVennAnonymousFunction.AddParameter("body", clsROperatorParameter:=clsVennOrOperator, bIncludeArgumentName:=False, iPosition:=0)
        End If
    End Sub

    Private Sub RemoveNonVennLayers()
        For Each strLayer As String In {"ggplot", "geom_bar", "geom_lollipop", "geom_text", "geom_treemap", "geom_treemap_text", "geom_text_wordcloud", "scale_size_area", "facets", "theme", strGgvenn, strPatchwork}
            clsBaseOperator.RemoveParameterByName(strLayer)
        Next
    End Sub

    Private Sub RefreshVennState()
        PopulateVennFactorLevels()
        If rdoVennDiagram.Checked Then
            UpdateVennParameters()
        End If
    End Sub

    Private Sub ucrReceiverVenn_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrReceiverVenn.ControlValueChanged
        RefreshVennState()
        If rdoVennDiagram.Checked Then
            ucrReceiverVenn.SetMeAsReceiver()
        End If
    End Sub

    Private Sub ucrInputVennFactorLevel_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrInputVennFactorLevel.ControlValueChanged
        Dim strSelectedText As String = ucrInputVennFactorLevel.GetText()
        If Not bPopulatingVennLevels AndAlso Not String.IsNullOrEmpty(strSelectedText) Then
            strVennFactorLevel = If(strSelectedText <> strVennTextVsNA, strSelectedText, "")
            If rdoVennDiagram.Checked Then
                UpdateVennParameters()
            End If
        End If
    End Sub

    Private Sub ucrChkVennDecimals_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrChkVennDecimals.ControlValueChanged
        If Not ucrChkVennDecimals.Checked Then
            ucrNudVennDecimals.Value = 0
            clsGgvennFunction.AddParameter("digits", "0", iPosition:=3)
        End If
    End Sub

    Private Sub UpdateParameter()
        Dim strChangedTextFreq As String = ucrInputReorderX.GetText()
        Dim strChangedTextValue As String = ucrInputAddReorder.GetText()
        Dim strChangeTextReorder As String = ucrInputReorderValue.GetText()
        If rdoFrequency.Checked Then
            Dim strFreqVar As String = ucrVariablesAsFactorForBarChart.GetVariableNames(False)
            Dim strByFactorFreq As String = ucrReceiverByFactor.GetVariableNames(False)

            If Not String.IsNullOrEmpty(strFreqVar) Then
                clsForecatsInfreq.AddParameter("f", "as.factor(" & strFreqVar & ")", iPosition:=0)
            End If
            If Not String.IsNullOrEmpty(strByFactorFreq) Then
                clsForecatsInfreqValue.AddParameter("f", "as.factor(" & strByFactorFreq & ")", iPosition:=0)
            End If
            If ucrChkReorderFrequency.Checked AndAlso Not String.IsNullOrEmpty(strFreqVar) Then
                Select Case strChangedTextFreq
                    Case strAscending
                        clsForecatsReverse.AddParameter("f", clsRFunctionParameter:=clsForecatsInfreq, iPosition:=0)
                        clsBarAesFunction.AddParameter("x", clsRFunctionParameter:=clsForecatsReverse, iPosition:=0)
                        clsPieAesFunction.AddParameter("x", clsRFunctionParameter:=clsForecatsReverse, iPosition:=0)
                    Case strDescending
                        clsBarAesFunction.AddParameter("x", clsRFunctionParameter:=clsForecatsInfreq, iPosition:=0)
                        clsPieAesFunction.AddParameter("x", clsRFunctionParameter:=clsForecatsInfreq, iPosition:=0)
                    Case strReverse
                        clsForecatsReverse.AddParameter("f", "as.factor(" & strFreqVar & ")", iPosition:=0)
                        clsBarAesFunction.AddParameter("x", clsRFunctionParameter:=clsForecatsReverse, iPosition:=0)
                        clsPieAesFunction.AddParameter("x", clsRFunctionParameter:=clsForecatsReverse, iPosition:=0)
                    Case strNone
                        clsBarAesFunction.AddParameter("x", strFreqVar, iPosition:=0)
                        clsPieAesFunction.AddParameter("x", strFreqVar, iPosition:=0)
                End Select
            Else
                clsBarAesFunction.AddParameter("x", strFreqVar, iPosition:=0)
                clsPieAesFunction.AddParameter("x", strFreqVar, iPosition:=0)
            End If
            If ucrChkPolarCoordinates.Checked Then
                If rdoPie.Checked OrElse rdoDonut.Checked Then
                    If ucrReceiverByFactor.IsEmpty Then
                        clsPieAesFunction.AddParameter("x", "1", iPosition:=0)
                        If Not String.IsNullOrEmpty(strFreqVar) Then
                            Select Case strChangedTextFreq
                                Case strAscending
                                    clsForecatsReverse.AddParameter("f", clsRFunctionParameter:=clsForecatsInfreq, iPosition:=0)
                                    clsPieAesFunction.AddParameter("fill", clsRFunctionParameter:=clsForecatsReverse, iPosition:=2)
                                Case strDescending
                                    clsPieAesFunction.AddParameter("fill", clsRFunctionParameter:=clsForecatsInfreq, iPosition:=2)
                                Case strReverse
                                    clsForecatsReverse.AddParameter("f", "as.factor(" & strFreqVar & ")", iPosition:=0)
                                    clsPieAesFunction.AddParameter("fill", clsRFunctionParameter:=clsForecatsReverse, iPosition:=2)
                                Case strNone
                                    clsPieAesFunction.AddParameter("fill", strFreqVar, iPosition:=2)
                            End Select
                        Else
                            clsPieAesFunction.AddParameter("fill", strFreqVar, iPosition:=2)
                        End If
                    End If
                End If
            End If
            If Not ucrReceiverByFactor.IsEmpty Then
                Select Case strChangedTextValue
                    Case strAscending
                        clsForecatsReverseValue.AddParameter("f", clsRFunctionParameter:=clsForecatsInfreqValue, iPosition:=0)
                        clsBarAesFunction.AddParameter("fill", clsRFunctionParameter:=clsForecatsReverseValue, iPosition:=1)
                        clsPieAesFunction.AddParameter("fill", clsRFunctionParameter:=clsForecatsReverseValue, iPosition:=2)
                    Case strDescending
                        clsBarAesFunction.AddParameter("fill", clsRFunctionParameter:=clsForecatsInfreqValue, iPosition:=1)
                        clsPieAesFunction.AddParameter("fill", clsRFunctionParameter:=clsForecatsInfreqValue, iPosition:=2)
                    Case strReverse
                        If Not String.IsNullOrEmpty(strByFactorFreq) Then
                            clsForecatsReverseValue.AddParameter("f", "as.factor(" & strByFactorFreq & ")", iPosition:=0)
                            clsBarAesFunction.AddParameter("fill", clsRFunctionParameter:=clsForecatsReverseValue, iPosition:=1)
                            clsPieAesFunction.AddParameter("fill", clsRFunctionParameter:=clsForecatsReverseValue, iPosition:=2)
                        Else
                            clsBarAesFunction.AddParameter("fill", strByFactorFreq, iPosition:=1)
                            clsPieAesFunction.AddParameter("fill", strByFactorFreq, iPosition:=2)
                        End If
                    Case strNone
                        clsBarAesFunction.AddParameter("fill", strByFactorFreq, iPosition:=1)
                        clsPieAesFunction.AddParameter("fill", strByFactorFreq, iPosition:=2)
                End Select
            End If
        ElseIf rdoValue.Checked Then
            Dim strXVariable As String = ucrReceiverX.GetVariableNames(False)
            Dim strYVariable As String = ucrVariablesAsFactorForBarChart.GetVariableNames(False)
            Dim bCanReorderX As Boolean = ucrChkReorderValue.Checked AndAlso Not ucrReceiverX.IsEmpty AndAlso Not String.IsNullOrEmpty(strXVariable)

            clsReorderFunction.AddParameter("x", strXVariable, iPosition:=0)
            clsReorderFunctionValue.AddParameter("x", strXVariable, iPosition:=0)
            If bCanReorderX Then
                Select Case strChangeTextReorder
                    Case strAscending
                        clsReorderFunction.AddParameter("X", strYVariable, iPosition:=1)
                        clsBarAesFunction.AddParameter("x", clsRFunctionParameter:=clsReorderFunction, iPosition:=0)
                        clsPieAesFunction.AddParameter("x", clsRFunctionParameter:=clsReorderFunction, iPosition:=0)
                        clsGeomLollipopAesFunction.AddParameter("x", clsRFunctionParameter:=clsReorderFunction, iPosition:=0)
                    Case strDescending
                        clsReorderFunction.AddParameter("X", "-" & strYVariable, iPosition:=1)
                        clsBarAesFunction.AddParameter("x", clsRFunctionParameter:=clsReorderFunction, iPosition:=0)
                        clsPieAesFunction.AddParameter("x", clsRFunctionParameter:=clsReorderFunction, iPosition:=0)
                        clsGeomLollipopAesFunction.AddParameter("x", clsRFunctionParameter:=clsReorderFunction, iPosition:=0)
                    Case strReverse
                        clsForecatsReverse.AddParameter("f", "as.factor(" & strXVariable & ")", iPosition:=0)
                        clsBarAesFunction.AddParameter("x", clsRFunctionParameter:=clsForecatsReverse, iPosition:=0)
                        clsPieAesFunction.AddParameter("x", clsRFunctionParameter:=clsForecatsReverse, iPosition:=0)
                        clsGeomLollipopAesFunction.AddParameter("x", clsRFunctionParameter:=clsForecatsReverse, iPosition:=0)
                    Case strNone
                        clsBarAesFunction.AddParameter("x", strXVariable, iPosition:=0)
                        clsPieAesFunction.AddParameter("x", strXVariable, iPosition:=0)
                        clsGeomLollipopAesFunction.AddParameter("x", strXVariable, iPosition:=0)
                End Select
            Else
                clsBarAesFunction.AddParameter("x", strXVariable, iPosition:=1)
                clsPieAesFunction.AddParameter("x", strXVariable, iPosition:=0)
                clsGeomLollipopAesFunction.AddParameter("x", strXVariable, iPosition:=1)
            End If
            If ucrChkPolarCoordinates.Checked Then
                If rdoPie.Checked OrElse rdoDonut.Checked Then
                    If ucrReceiverByFactor.IsEmpty Then
                        clsPieAesFunction.AddParameter("x", "1", iPosition:=0)
                        If bCanReorderX Then
                            Select Case strChangeTextReorder
                                Case strAscending
                                    clsReorderFunctionValue.AddParameter("X", strYVariable, iPosition:=1)
                                    clsPieAesFunction.AddParameter("fill", clsRFunctionParameter:=clsReorderFunctionValue, iPosition:=2)
                                Case strDescending
                                    clsReorderFunctionValue.AddParameter("X", "-" & strYVariable, iPosition:=1)
                                    clsPieAesFunction.AddParameter("fill", clsRFunctionParameter:=clsReorderFunctionValue, iPosition:=2)
                                Case strReverse
                                    clsForecatsReverseValue.AddParameter("f", "as.factor(" & strXVariable & ")", iPosition:=0)
                                    clsPieAesFunction.AddParameter("fill", clsRFunctionParameter:=clsForecatsReverseValue, iPosition:=2)
                                Case strNone
                                    clsPieAesFunction.AddParameter("fill", strXVariable, iPosition:=2)
                            End Select
                        Else
                            clsPieAesFunction.AddParameter("fill", strXVariable, iPosition:=2)
                        End If
                    End If
                End If
            End If
            If Not ucrReceiverByFactor.IsEmpty Then
                Dim strByFactor As String = ucrReceiverByFactor.GetVariableNames(False)
                Select Case strChangedTextValue
                    Case strAscending
                        clsReorderFunctionValue.AddParameter("X", strYVariable, iPosition:=1)
                        clsBarAesFunction.AddParameter("fill", clsRFunctionParameter:=clsReorderFunctionValue, iPosition:=2)
                        clsPieAesFunction.AddParameter("fill", clsRFunctionParameter:=clsReorderFunctionValue, iPosition:=2)
                        clsGeomLollipopAesFunction.AddParameter("colour", clsRFunctionParameter:=clsReorderFunctionValue, iPosition:=2)
                    Case strDescending
                        clsReorderFunctionValue.AddParameter("X", "-" & strYVariable, iPosition:=1)
                        clsBarAesFunction.AddParameter("fill", clsRFunctionParameter:=clsReorderFunctionValue, iPosition:=2)
                        clsPieAesFunction.AddParameter("fill", clsRFunctionParameter:=clsReorderFunctionValue, iPosition:=2)
                        clsGeomLollipopAesFunction.AddParameter("colour", clsRFunctionParameter:=clsReorderFunctionValue, iPosition:=2)
                    Case strReverse
                        If Not String.IsNullOrEmpty(strByFactor) Then
                            clsForecatsReverseValue.AddParameter("f", "as.factor(" & strByFactor & ")", iPosition:=0)
                            clsBarAesFunction.AddParameter("fill", clsRFunctionParameter:=clsForecatsReverseValue, iPosition:=2)
                            clsPieAesFunction.AddParameter("fill", clsRFunctionParameter:=clsForecatsReverseValue, iPosition:=2)
                            clsGeomLollipopAesFunction.AddParameter("colour", clsRFunctionParameter:=clsForecatsReverseValue, iPosition:=2)
                        Else
                            clsBarAesFunction.AddParameter("fill", strByFactor, iPosition:=1)
                            clsPieAesFunction.AddParameter("fill", strByFactor, iPosition:=2)
                            clsGeomLollipopAesFunction.AddParameter("colour", strByFactor, iPosition:=1)
                        End If
                    Case strNone
                        clsBarAesFunction.AddParameter("fill", strByFactor, iPosition:=1)
                        clsPieAesFunction.AddParameter("fill", strByFactor, iPosition:=2)
                        clsGeomLollipopAesFunction.AddParameter("colour", strByFactor, iPosition:=1)
                End Select
            End If
        ElseIf rdoVennDiagram.Checked Then
            UpdateVennParameters()
        End If
    End Sub

    Private Sub ChangeParameterName()
        clsBaseOperator.RemoveParameterByName("geom_lollipop")
        clsBarAesFunction.RemoveParameterByName("x")
        clsBarAesFunction.RemoveParameterByName("y")
        clsPieAesFunction.RemoveParameterByName("x")
        clsPieAesFunction.RemoveParameterByName("y")
        clsPieAesFunction.RemoveParameterByName("fill")
        clsRggplotFunction.RemoveParameterByName("mapping")
        clsRggplotFunction.RemoveParameterByName("aes")
        clsGeomLollipopAesFunction.RemoveParameterByName("x")
        clsGeomLollipopAesFunction.RemoveParameterByName("y")
        clsGeomLollipopAesFunction.RemoveParameterByName("colour")
        clsRgeomBarFunction1.RemoveParameterByName("stat")
        clsRgeomBarFunction2.RemoveParameterByName("stat")
        clsRgeomBarFunction.RemoveParameterByName("stat")
        If rdoValue.Checked Then
            clsBarAesFunction.AddParameter("x", ucrReceiverX.GetVariableNames(False), iPosition:=0)
            clsBarAesFunction.AddParameter("y", ucrVariablesAsFactorForBarChart.GetVariableNames(False), iPosition:=1)
            clsBarAesFunction.AddParameter("fill", ucrReceiverByFactor.GetVariableNames(False), iPosition:=2)
            clsPieAesFunction.AddParameter("x", ucrReceiverX.GetVariableNames(False), iPosition:=0)
            clsPieAesFunction.AddParameter("y", ucrVariablesAsFactorForBarChart.GetVariableNames(False), iPosition:=1)
            clsPieAesFunction.AddParameter("fill", ucrReceiverByFactor.GetVariableNames(False), iPosition:=2)
            clsRggplotFunction.AddParameter("mapping", clsRFunctionParameter:=clsBarAesFunction, iPosition:=1)
            If ucrChkPolarCoordinates.Checked Then
                clsRggplotFunction.RemoveParameterByName("mapping")
                clsRggplotFunction.AddParameter("aes", clsRFunctionParameter:=clsPieAesFunction, iPosition:=1, bIncludeArgumentName:=False)
            End If
            clsGeomLollipopAesFunction.AddParameter("x", ucrReceiverX.GetVariableNames(False), iPosition:=0)
            clsGeomLollipopAesFunction.AddParameter("y", ucrVariablesAsFactorForBarChart.GetVariableNames(False), iPosition:=1)
            clsGeomLollipopAesFunction.AddParameter("colour", ucrReceiverByFactor.GetVariableNames(False), iPosition:=2)
            clsRgeomBarFunction1.AddParameter("stat", Chr(34) & "identity" & Chr(34), iPosition:=2)
            clsRgeomBarFunction2.AddParameter("stat", Chr(34) & "identity" & Chr(34), iPosition:=1)
            clsRgeomBarFunction.AddParameter("stat", Chr(34) & "identity" & Chr(34), iPosition:=1)
            clsBaseOperator.AddParameter("geom_bar", clsRFunctionParameter:=clsRgeomBarFunction, iPosition:=2)
            clsBaseOperator.RemoveParameterByName("geom_treemap")
            clsBaseOperator.RemoveParameterByName("geom_treemap_text")
            clsBaseOperator.RemoveParameterByName("geom_text_wordcloud")
            clsBaseOperator.RemoveParameterByName(strGgvenn)
            clsBaseOperator.RemoveParameterByName(strPatchwork)
            If ucrReceiverX.IsEmpty Then
                clsBarAesFunction.AddParameter("x", Chr(34) & Chr(34), iPosition:=0)
                clsPieAesFunction.AddParameter("x", Chr(34) & Chr(34), iPosition:=0)
                clsGeomLollipopAesFunction.AddParameter("x", Chr(34) & Chr(34), iPosition:=0)
            End If
            If ucrVariablesAsFactorForBarChart.IsEmpty Then
                clsBarAesFunction.AddParameter("y", Chr(34) & Chr(34), iPosition:=1)
                clsPieAesFunction.AddParameter("y", Chr(34) & Chr(34), iPosition:=1)
            End If
            If ucrReceiverByFactor.IsEmpty Then
                clsBarAesFunction.AddParameter("fill", Chr(34) & Chr(34), iPosition:=2)
                clsPieAesFunction.AddParameter("fill", Chr(34) & Chr(34), iPosition:=2)
                clsRgeomBarFunction.RemoveParameterByName("position")
                clsGeomLollipopAesFunction.AddParameter("colour", Chr(34) & Chr(34), iPosition:=2)
            End If
            If ucrChkLollipop.Checked Then
                clsRggplotFunction.AddParameter("mapping", clsRFunctionParameter:=clsGeomLollipopAesFunction, iPosition:=1)
                clsBaseOperator.AddParameter("geom_lollipop", clsRFunctionParameter:=clsGeomLollipopFunction, iPosition:=2)
                clsBaseOperator.RemoveParameterByName("geom_bar")
            End If
        ElseIf rdoFrequency.Checked Then
            clsRggplotFunction.AddParameter("mapping", clsRFunctionParameter:=clsBarAesFunction, iPosition:=1)
            If ucrChkPolarCoordinates.Checked Then
                clsRggplotFunction.RemoveParameterByName("mapping")
                clsRggplotFunction.AddParameter("aes", clsRFunctionParameter:=clsPieAesFunction, iPosition:=1, bIncludeArgumentName:=False)
            Else
                If ucrVariablesAsFactorForBarChart.IsEmpty Then
                    clsBarAesFunction.AddParameter("x", Chr(34) & Chr(34), iPosition:=0)
                    clsPieAesFunction.AddParameter("x", Chr(34) & Chr(34), iPosition:=0)
                Else
                    clsBarAesFunction.AddParameter("x", ucrVariablesAsFactorForBarChart.GetVariableNames(False), iPosition:=1)
                    clsPieAesFunction.AddParameter("x", ucrVariablesAsFactorForBarChart.GetVariableNames(False), iPosition:=1)
                End If
                If ucrReceiverByFactor.IsEmpty Then
                    clsBarAesFunction.AddParameter("fill", Chr(34) & Chr(34), iPosition:=1)
                    clsPieAesFunction.AddParameter("fill", Chr(34) & Chr(34), iPosition:=1)
                    clsRgeomBarFunction.RemoveParameterByName("position")
                Else
                    clsBarAesFunction.AddParameter("fill", ucrReceiverByFactor.GetVariableNames(False), iPosition:=1)
                    clsPieAesFunction.AddParameter("fill", ucrReceiverByFactor.GetVariableNames(False), iPosition:=1)
                End If
                clsRgeomBarFunction.AddParameter("stat", Chr(34) & "count" & Chr(34), iPosition:=1)
                clsRgeomBarFunction2.RemoveParameterByName("stat")
            End If
            clsRgeomBarFunction.AddParameter("stat", Chr(34) & "count" & Chr(34), iPosition:=1)
            clsBaseOperator.RemoveParameterByName("geom_treemap")
            clsBaseOperator.RemoveParameterByName("geom_text_wordcloud")
            clsBaseOperator.RemoveParameterByName(strGgvenn)
            clsBaseOperator.RemoveParameterByName(strPatchwork)
            If Not clsBaseOperator.ContainsParameter(GgplotDefaults.clsDefaultThemeParameter.strArgumentName) Then
                clsBaseOperator.AddParameter(GgplotDefaults.clsDefaultThemeParameter.Clone())
            End If
        ElseIf rdoTreeMap.Checked Then
            clsBaseOperator.RemoveParameterByName("geom_bar")
            clsBaseOperator.RemoveParameterByName("geom_text")
            clsBaseOperator.RemoveParameterByName("geom_text_wordcloud")
            clsBaseOperator.RemoveParameterByName(strGgvenn)
            clsBaseOperator.RemoveParameterByName(strPatchwork)
            clsRggplotFunction.AddParameter("mapping", clsRFunctionParameter:=clsGeomTreemapAesFunction, iPosition:=1)
            clsBaseOperator.AddParameter("geom_treemap", clsRFunctionParameter:=clsGeomTreemapFunction, iPosition:=2)
        ElseIf rdoWordCloud.Checked Then
            clsBaseOperator.RemoveParameterByName("geom_treemap")
            clsBaseOperator.RemoveParameterByName("geom_treemap_text")
            clsBaseOperator.RemoveParameterByName("geom_bar")
            clsBaseOperator.RemoveParameterByName(strGgvenn)
            clsBaseOperator.RemoveParameterByName(strPatchwork)
            clsRggplotFunction.AddParameter("mapping", clsRFunctionParameter:=clsGeomTextWordcloudAesFunction, iPosition:=1)
            clsBaseOperator.AddParameter("geom_text_wordcloud", clsRFunctionParameter:=clsGeomTextWordcloudFunction, iPosition:=2)
            If ucrChkIncreaseSize.Checked Then
                clsBaseOperator.AddParameter("scale_size_area", clsRFunctionParameter:=clsScaleSizeAreaFunction, iPosition:=3)
            Else
                clsBaseOperator.RemoveParameterByName("scale_size_area")
            End If
        ElseIf rdoVennDiagram.Checked Then
            RemoveNonVennLayers()
            UpdateVennParameters()
            If IsVennFaceted() Then
                clsBaseOperator.AddParameter(strPatchwork, clsRFunctionParameter:=clsVennPatchworkFunction, iPosition:=0)
            Else
                clsBaseOperator.AddParameter(strGgvenn, clsRFunctionParameter:=clsGgvennFunction, iPosition:=0)
            End If
        End If
        UpdateParameter()
    End Sub

    Private Sub AutoFacetStation()
        Dim currentReceiver As ucrReceiver = ucrBarChartSelector.CurrentReceiver

        If currentReceiver IsNot Nothing Then
            ucr1stFactorReceiver.AddItemsWithMetadataProperty(ucrBarChartSelector.ucrAvailableDataFrames.cboAvailableDataFrames.Text, "Climatic_Type", {"station_label"})
            currentReceiver.SetMeAsReceiver()
            AddRemoveGroupBy()
        End If
    End Sub

    Private Sub ucrInput_ControlValueChanged(ucrChangedControl As ucrInputComboBox) Handles ucrInputStation.ControlValueChanged
        If Not bUpdateComboOptions Then
            Exit Sub
        End If

        Dim strChangedText As String = ucrChangedControl.GetText()
        If strChangedText <> strNone Then
            If Not (strChangedText = strFacetCol OrElse strChangedText = strFacetColAll _
            OrElse strChangedText = strFacetRow OrElse strChangedText = strFacetRowAll OrElse strChangedText = strFacetRowAndCol OrElse strChangedText = strFacetRowAndColAll) _
            AndAlso Not ucrInputStation.Equals(ucrChangedControl) _
            AndAlso ucrInputStation.GetText() = strChangedText Then

                bUpdateComboOptions = False
                Try
                    ucrInputStation.SetName(strNone)
                Finally
                    bUpdateComboOptions = True
                End Try
            End If
            If (strChangedText = strFacetWrap AndAlso
            (ucrInputStation.GetText = strFacetRow OrElse ucrInputStation.GetText = strFacetRowAll _
            OrElse ucrInputStation.GetText = strFacetCol OrElse ucrInputStation.GetText = strFacetColAll _
            OrElse ucrInputStation.GetText = strFacetRowAndCol OrElse ucrInputStation.GetText = strFacetRowAndColAll)) _
        OrElse ((strChangedText = strFacetRow OrElse strChangedText = strFacetRowAll) _
            AndAlso ucrInputStation.GetText = strFacetWrap) _
        OrElse ((strChangedText = strFacetCol OrElse strChangedText = strFacetColAll) _
            AndAlso ucrInputStation.GetText = strFacetWrap) _
            OrElse ((strChangedText = strFacetRowAndCol OrElse strChangedText = strFacetRowAndColAll) _
             AndAlso ucrInputStation.GetText = strFacetWrap) Then

                ucrInputStation.SetName(strNone)
            End If
        End If
        UpdateParameters()
        AddRemoveFacets()
        AddRemoveGroupBy()
    End Sub

    Private Sub UpdateParameters()
        clsBaseOperator.RemoveParameterByName("facets")
        bUpdatingParameters = True
        ucr1stFactorReceiver.SetRCode(clsRowVarsFunction)

        If Not clsRFacetFunction.ContainsParameter("x") Then
            clsRFacetFunction.AddParameter("x", Chr(34) & Chr(34))
        End If

        If bNotSubdialogue Then
            clsFacetFunction.ClearParameters()
        End If

        bUpdatingParameters = False
    End Sub

    Private Sub AddRemoveFacets()
        Dim bWrap As Boolean = False
        Dim bCol As Boolean = False
        Dim bRow As Boolean = False
        Dim bColAll As Boolean = False
        Dim bRowAll As Boolean = False
        Dim bRowsAndCols As Boolean = False
        Dim bRowsAndColsAll As Boolean = False

        If bUpdatingParameters Then
            Exit Sub
        End If

        If rdoVennDiagram.Checked Then
            ChangeParameterName()
        Else
            clsBaseOperator.RemoveParameterByName("facets")

            If Not ucr1stFactorReceiver.IsEmpty Then
                Select Case ucrInputStation.GetText()
                    Case strFacetWrap
                        bWrap = True
                    Case strFacetCol
                        bCol = True
                    Case strFacetRow
                        bRow = True
                    Case strFacetColAll
                        bColAll = True
                    Case strFacetRowAll
                        bRowAll = True
                    Case strFacetRowAndCol
                        bRowsAndCols = True
                    Case strFacetRowAndColAll
                        bRowsAndColsAll = True
                End Select
            End If
            If bWrap OrElse bRow OrElse bCol OrElse bColAll OrElse bRowAll OrElse bRowsAndCols OrElse bRowsAndColsAll Then
                clsBaseOperator.AddParameter("facets", clsRFunctionParameter:=clsFacetFunction)
            End If
            If bWrap Then
                clsFacetFunction.SetRCommand("facet_wrap")
                clsFacetFunction.AddParameter("facets", clsRFunctionParameter:=clsRowVarsFunction, iPosition:=0)
                clsFacetFunction.RemoveParameterByName("rows")
                clsFacetFunction.RemoveParameterByName("cols")
            Else
                clsFacetFunction.RemoveParameterByName("facets")
            End If

            If bRow OrElse bCol OrElse bRowAll OrElse bColAll OrElse bRowsAndCols OrElse bRowsAndColsAll Then
                clsFacetFunction.SetRCommand("facet_grid")
                clsFacetFunction.RemoveParameterByName("facets")
            End If

            If bRowsAndCols OrElse bRowsAndColsAll Then
                clsRowVarsFunction.RemoveParameterByName("cols")
            ElseIf Not String.IsNullOrEmpty(sdgPlots.SecondFacetVariable) Then
                clsRowVarsFunction.AddParameter("cols",
                                        sdgPlots.SecondFacetVariable, bIncludeArgumentName:=False,
                                        iPosition:=1)
            End If

            If bRowAll OrElse bColAll OrElse bRowsAndColsAll Then
                clsFacetFunction.AddParameter("margins", "TRUE")
            ElseIf bRow OrElse bCol OrElse bRowsAndCols Then
                clsFacetFunction.AddParameter("margins", "FALSE")
            Else
                clsFacetFunction.RemoveParameterByName("margins")
            End If

            If bRowsAndCols OrElse bRowsAndColsAll Then
                clsFacetFunction.AddParameter("rows", clsRFunctionParameter:=clsRowVarsFunction, iPosition:=0)
                clsFacetFunction.AddParameter("cols", clsRFunctionParameter:=clsColVarsFunction, iPosition:=1)
            ElseIf bRow OrElse bRowAll Then
                clsFacetFunction.AddParameter("rows", clsRFunctionParameter:=clsRowVarsFunction, iPosition:=0)
                clsFacetFunction.RemoveParameterByName("cols")
            ElseIf bCol OrElse bColAll Then
                clsFacetFunction.AddParameter("cols", clsRFunctionParameter:=clsRowVarsFunction, iPosition:=0)
                clsFacetFunction.RemoveParameterByName("rows")
            End If
            ' Update facet_wrap direction ("dir") from Plot Options.
            sdgPlots.SetFacetWrapDirection()
        End If
    End Sub

    Private Sub ucr1stFactorReceiver_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucr1stFactorReceiver.ControlValueChanged, ucrReceiverX.ControlValueChanged
        AddRemoveFacets()
        AddRemoveGroupBy()
    End Sub

    Private Sub GetParameterValue(clsOperator As ROperator)
        Dim i As Integer = 0
        For Each clsTempParam As RParameter In clsOperator.clsParameters
            If clsTempParam.strArgumentValue <> "" AndAlso clsTempParam.strArgumentValue <> "." Then
                clsGroupByFunction.AddParameter(i, clsTempParam.strArgumentValue, bIncludeArgumentName:=False, iPosition:=i)
                i = i + 1
            End If
        Next
    End Sub

    Private Sub AddRemoveGroupBy()
        If clsPipeOperator.ContainsParameter("mutate") Then
            clsGroupByFunction.ClearParameters()
            If clsBaseOperator.ContainsParameter("facets") Then
                Select Case ucrInputStation.GetText()
                    Case strFacetWrap
                        'GetParameterValue(clsFacetVariablesOperator)
                End Select
            End If

            If clsGroupByFunction.iParameterCount > 0 Then
                clsPipeOperator.AddParameter("group_by", clsRFunctionParameter:=clsGroupByFunction, iPosition:=1)
            Else
                clsPipeOperator.RemoveParameterByName("group_by")
            End If
        Else
            clsPipeOperator.RemoveParameterByName("group_by")
        End If
        SetPipeAssignTo()
    End Sub

    Private Sub SetPipeAssignTo()
        If ucrBarChartSelector.ucrAvailableDataFrames.cboAvailableDataFrames.Text <> "" AndAlso clsPipeOperator.clsParameters.Count > 1 Then
            clsPipeOperator.SetAssignTo(ucrBarChartSelector.ucrAvailableDataFrames.cboAvailableDataFrames.Text)
        Else
            clsPipeOperator.RemoveAssignTo()
        End If
    End Sub

    Private Sub ucrBarChartSelector_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrBarChartSelector.ControlValueChanged
        AutoFacetStation()
        SetPipeAssignTo()
        If rdoVennDiagram.Checked Then
            RefreshVennState()
        End If
    End Sub

    Private Sub ucrPnlOptions_ControlValueChanged() Handles ucrPnlOptions.ControlValueChanged, ucrVariablesAsFactorForBarChart.ControlValueChanged,
        ucrReceiverX.ControlValueChanged, ucrReceiverByFactor.ControlValueChanged, ucrReceiverLabel.ControlValueChanged,
        ucrChkAddLabelsText.ControlValueChanged, ucrChkReorderValue.ControlValueChanged, ucrInputReorderX.ControlValueChanged,
        ucrInputAddReorder.ControlValueChanged, ucrInputReorderValue.ControlValueChanged, ucrNudMaxSize.ControlValueChanged,
        ucrChkIncreaseSize.ControlValueChanged, ucrChkLollipop.ControlValueChanged
        ShowHideControl()
        SetFacetStationItems()
        SetDialogOptions()
        EnableDisablesOptions()
        ChangeParameterName()
        AddStatsParm()
        HideShowWidth()
        AddRemoveCountLabel()
        If rdoTreeMap.Checked Then
            ucrReceiverArea.SetMeAsReceiver()
        ElseIf rdoWordCloud.Checked Then
            ucrReceiverWordcloudLabel.SetMeAsReceiver()
        ElseIf rdoVennDiagram.Checked Then
            ucrReceiverVenn.SetMeAsReceiver()
        End If
    End Sub

    Private Sub ucrReceiverByFactor_ControlContentsChanged() Handles ucrReceiverByFactor.ControlContentsChanged, ucrPnlOptions.ControlValueChanged
        ucrChkBacktoback.Enabled = If(Not ucrReceiverByFactor.IsEmpty AndAlso (rdoFrequency.Checked OrElse rdoValue.Checked), True, False)
    End Sub

    Private Sub ucrReceiverX_ControlContentsChanged() Handles ucrReceiverX.ControlContentsChanged, ucrPnlOptions.ControlValueChanged
        If Not ucrReceiverX.Visible AndAlso (rdoFrequency.Checked OrElse rdoValue.Checked) Then
            ucrVariablesAsFactorForBarChart.SetMeAsReceiver()
        End If
    End Sub

    Private Sub ucrChkBacktoback_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrChkBacktoback.ControlValueChanged,
        ucrVariablesAsFactorForBarChart.ControlValueChanged, ucrReceiverX.ControlValueChanged, ucrPnlOptions.ControlContentsChanged
        clsBaseOperator.RemoveParameterByName("geom_bar1")
        clsBaseOperator.RemoveParameterByName("geom_bar2")
        clsBaseOperator.RemoveParameterByName("scale_y_symmetric")
        clsAesFunction1.RemoveParameterByName("y")
        clsAesFunction2.RemoveParameterByName("y")
        clsRgeomBarFunction2.RemoveParameterByName("aes")
        clsRgeomBarFunction1.RemoveParameterByName("aes")
        clsRggplotFunction.RemoveParameterByName("aes")
        If rdoFrequency.Checked OrElse rdoValue.Checked Then
            ucrChkPolarCoordinates.Enabled = True
            clsBaseOperator.AddParameter("geom_bar", clsRFunctionParameter:=clsRgeomBarFunction, iPosition:=2)
            clsRggplotFunction.AddParameter("mapping", clsRFunctionParameter:=clsBarAesFunction, iPosition:=1)
            If ucrChkBacktoback.Checked Then
                ucrChkPolarCoordinates.Enabled = False
                ucrChkPolarCoordinates.Checked = Not ucrChkBacktoback.Checked
                clsBaseOperator.RemoveParameterByName("geom_bar")
                clsSubsetFunction1.AddParameter("data", ucrBarChartSelector.ucrAvailableDataFrames.cboAvailableDataFrames.Text, iPosition:=1, bIncludeArgumentName:=False)
                clsSubsetFunction1.AddParameter("subset", clsROperatorParameter:=clsIsEqualToOperator1, iPosition:=2, bIncludeArgumentName:=False)
                clsSubsetFunction2.AddParameter("data", ucrBarChartSelector.ucrAvailableDataFrames.cboAvailableDataFrames.Text, iPosition:=1, bIncludeArgumentName:=False)
                clsSubsetFunction2.AddParameter("subset", clsROperatorParameter:=clsIsEqualToOperator2, iPosition:=2, bIncludeArgumentName:=False)
                clsBaseOperator.AddParameter("geom_bar2", clsRFunctionParameter:=clsRgeomBarFunction2, iPosition:=1)
                clsBaseOperator.AddParameter("geom_bar1", clsRFunctionParameter:=clsRgeomBarFunction1, iPosition:=2)
                clsBaseOperator.AddParameter("scale_y_symmetric", clsRFunctionParameter:=clsScaleYSymmetricFunction, iPosition:=3)
                If rdoValue.Checked Then
                    clsAesFunction1.AddParameter("y", ucrVariablesAsFactorForBarChart.GetVariableNames(False), iPosition:=0)
                    clsAesFunction2.AddParameter("y", "-" & ucrVariablesAsFactorForBarChart.GetVariableNames(False), iPosition:=0)
                    clsRgeomBarFunction2.AddParameter("aes", clsRFunctionParameter:=clsAesFunction1, iPosition:=1)
                    clsRgeomBarFunction1.AddParameter("aes", clsRFunctionParameter:=clsAesFunction2, iPosition:=1)
                Else
                    clsAesFunction1.AddParameter("y", "after_stat(count) * (-1)", iPosition:=0)
                    clsRgeomBarFunction1.AddParameter("aes", clsRFunctionParameter:=clsAesFunction1, iPosition:=1, bIncludeArgumentName:=False)
                End If
            End If
        Else
            clsBaseOperator.RemoveParameterByName("geom_bar")
            clsRggplotFunction.RemoveParameterByName("mapping")
        End If
        ChangeParameterName()
        SetGeomTextOptions()
        HideShowWidth()
        AddStatsParm()
    End Sub

    Private Sub ucrChkPolarCoordinates_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrChkPolarCoordinates.ControlValueChanged, ucrPnlPolar.ControlValueChanged,
        ucrChkReorderValue.ControlValueChanged, ucrChkReorderFrequency.ControlValueChanged, ucrChkAddLabelsText.ControlValueChanged
        ' adding coordpolar geom
        clsBaseOperator.RemoveParameterByName("coordpolar")
        ChangeParameterName()
        If Not rdoDonut.Checked OrElse Not ucrChkPolarCoordinates.Checked Then
            clsBaseOperator.RemoveParameterByName("scale")
        End If
        If ucrChkPolarCoordinates.Checked Then
            ucrChkBacktoback.Checked = Not ucrChkPolarCoordinates.Checked
            If rdoDonut.Checked Then
                clsBaseOperator.AddParameter("scale", clsRFunctionParameter:=clsScaleXdiscretFunction, iPosition:=4, bIncludeArgumentName:=False)
            End If
            clsBaseOperator.AddParameter("coordpolar", clsRFunctionParameter:=clsPolarCoordFunction, iPosition:=3)
        End If
    End Sub

    Private Sub ucrChkAddLabelsText_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrChkAddLabelsText.ControlValueChanged
        AddRemoveCountLabel()
        If ucrChkAddLabelsText.Checked Then
            clsBaseOperator.AddParameter("geom_text", clsRFunctionParameter:=clsGeomTextFunction, iPosition:=5)
        Else
            clsBaseOperator.RemoveParameterByName("geom_text")
        End If
    End Sub

    Private Sub SetGeomTextOptions()
        If ucrInputBarChartPositions.GetText = "Stack" Then
            clsGeomTextFunction.AddParameter("position", "position_stack(vjust = 0.9)", iPosition:=2)
        ElseIf ucrInputBarChartPositions.GetText = "Fill" Then
            clsGeomTextFunction.AddParameter("position", "position_fill(vjust = 0.9)", iPosition:=2)
        ElseIf ucrInputBarChartPositions.GetText = "Dodge" Then
            clsGeomTextFunction.AddParameter("position", "position_dodge(width = 0.9)", iPosition:=2)
        ElseIf ucrInputBarChartPositions.GetText = "Jitter" Then
            clsGeomTextFunction.AddParameter("position", "position_jitter(width = 0.9)", iPosition:=2)
        ElseIf ucrInputBarChartPositions.GetText = "Stack in reverse" Then
            clsGeomTextFunction.AddParameter("position", "position_stack(vjust = 0.5, reverse = TRUE)", iPosition:=2)
        ElseIf ucrInputBarChartPositions.GetText = "Fill in reverse" Then
            clsGeomTextFunction.AddParameter("position", "position_fill(reverse = TRUE)", iPosition:=2)
        Else
            clsGeomTextFunction.AddParameter("position", "position_identity()", iPosition:=2)
        End If
    End Sub

    Private Sub AddRemoveCountLabel()
        clsGeomTextFunction.RemoveParameterByName("stat")
        clsTextAesFunction.RemoveParameterByName("label")

        If ucrChkAddLabelsText.Checked AndAlso Not clsTextAesFunction.clsParameters.FindIndex(Function(x) x.strArgumentName = "label") >= 0 Then
            If rdoFrequency.Checked Then
                clsTextAesFunction.AddParameter("label", "..count..", iPosition:=0)
                clsGeomTextFunction.AddParameter("stat", """count""", iPosition:=0)
            Else
                clsTextAesFunction.AddParameter("label", ucrVariablesAsFactorForBarChart.GetVariableNames(False), iPosition:=0)
            End If
        End If
    End Sub

    Private Sub ucrInputBarChartPositions_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrInputBarChartPositions.ControlValueChanged
        SetGeomTextOptions()
    End Sub

    Private Sub ucrSaveBar_ControlContentsChanged(ucrChangedControl As ucrCore) Handles ucrVariablesAsFactorForBarChart.ControlContentsChanged,
        ucrReceiverByFactor.ControlContentsChanged, ucrSaveBar.ControlContentsChanged, ucrReceiverX.ControlContentsChanged,
        ucrPnlOptions.ControlContentsChanged, ucrChkBacktoback.ControlContentsChanged, ucrChkPolarCoordinates.ControlContentsChanged,
        ucrReceiverArea.ControlContentsChanged, ucrReceiverFill.ControlContentsChanged, ucrReceiverLabel.ControlContentsChanged,
        ucrChkAddLabelsText.ControlContentsChanged, ucrChkAddLabelsTreemap.ControlContentsChanged, ucrReceiverWordcloudLabel.ControlContentsChanged,
        ucrReceiverWordcloudSize.ControlContentsChanged, ucrReceiverWordcloudColor.ControlContentsChanged, ucrReceiverWordcloudAngle.ControlContentsChanged,
        ucrChkIncreaseSize.ControlContentsChanged, ucrReceiverVenn.ControlContentsChanged, ucr1stFactorReceiver.ControlContentsChanged,
        ucrInputStation.ControlValueChanged
        TestOkEnabled()
    End Sub

    Private Sub ucrChkAddLabelsTreemap_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrChkAddLabelsTreemap.ControlValueChanged
        EnableDisablesOptions()
        If ucrChkAddLabelsTreemap.Checked Then
            clsBaseOperator.AddParameter("geom_treemap_text", clsRFunctionParameter:=clsGeomTreemapTextFunction, iPosition:=3)
        Else
            clsBaseOperator.RemoveParameterByName("geom_treemap_text")
        End If
    End Sub

    Private Sub ucrChkBinWidth_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrChkBinWidth.ControlValueChanged, ucrInputWidth.ControlValueChanged, ucrVariablesAsFactorForBarChart.ControlValueChanged
        If ucrChkBinWidth.Checked AndAlso ucrVariablesAsFactorForBarChart.ucrSingleVariable.strCurrDataType = "numeric" Then
            clsRgeomBarFunction.AddParameter("binwidth", ucrInputWidth.GetText, iPosition:=4)
        Else
            clsRgeomBarFunction.RemoveParameterByName("binwidth")
        End If
        AddStatsParm()
        HideShowWidth()
    End Sub

    Private Sub HideShowWidth()
        If rdoFrequency.Checked AndAlso (Not ucrVariablesAsFactorForBarChart.IsEmpty AndAlso ucrVariablesAsFactorForBarChart.ucrSingleVariable.strCurrDataType = "numeric") Then
            ucrChkBinWidth.Visible = True
            ucrInputWidth.Visible = ucrChkBinWidth.Checked
        Else
            ucrChkBinWidth.Visible = False
            ucrInputWidth.Visible = False
        End If
    End Sub

    Private Sub AddStatsParm()
        If rdoFrequency.Checked AndAlso ucrChkBinWidth.Checked AndAlso ucrVariablesAsFactorForBarChart.ucrSingleVariable.strCurrDataType = "numeric" Then
            clsRgeomBarFunction.AddParameter("stat", Chr(34) & "bin" & Chr(34), iPosition:=1)
        Else
            ChangeParameterName()
        End If
    End Sub

    Private Sub ucrChkVennShowOutside_ControlValueChanged(ucrChangedControl As ucrCore) Handles ucrChkVennShowOutside.ControlValueChanged
        If ucrChkVennShowOutside.Checked AndAlso String.IsNullOrEmpty(ucrInputVennShowOutside.GetText()) Then
            ucrInputVennShowOutside.SetName(strNone)
        End If
    End Sub

End Class