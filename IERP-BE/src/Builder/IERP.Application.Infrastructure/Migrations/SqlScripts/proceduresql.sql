/****** Object:  StoredProcedure [dbo].[API_Accounts_GetAll]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_Accounts_GetAll] 
AS
BEGIN

	SELECT
		*,
		a.No AS GLAcct
	FROM main.Accounts a
	WHERE a.IsDeleted = 0
	ORDER BY a.SortOrder

END 
GO
/****** Object:  StoredProcedure [dbo].[API_CFCodes_Filter]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[API_CFCodes_Filter]
	@Type NVARCHAR(255) = NULL,
	@CFGroup NVARCHAR(100) = NULL,
	@SearchKey NVARCHAR(255) = NULL,
	@PageNumber INT,  
	@PageSize INT,
	@TotalRow INT OUT
AS
BEGIN

	SELECT 
		c.*
	INTO #InUseCFCodes
	FROM cmn.ConfigTexts c 
	WHERE c.ConfigGroup IN ('CFType','CFCodeActionType')


	SELECT 
		*
	INTO #AllCFCode
	FROM cmn.CFCodes c
		OUTER APPLY (
			SELECT 
				g.DisplayText  AS CFTypeText
			FROM #InUseCFCodes g
			WHERE g.ConfigGroup = 'CFType'
				AND g.ConfigValue = c.CFType
		) AS tDis	 
		OUTER APPLY (
			SELECT 
				g.DisplayText  AS ActionTypeText
			FROM #InUseCFCodes g
			WHERE g.ConfigGroup = 'CFCodeActionType'
				AND g.ConfigValue = c.ActionType
		) AS aDis
	WHERE c.IsDeleted = 0
		AND c.Type = @Type
		AND (@CFGroup IS NULL OR c.CFGroup = @CFGroup)
		AND (@SearchKey IS NULL 
				OR c.No LIKE N'%' + @SearchKey + '%' 
				OR c.Name LIKE N'%' + @SearchKey + '%'
				OR tDis.CFTypeText LIKE N'%' + @SearchKey + '%' 
				OR aDis.ActionTypeText LIKE N'%' + @SearchKey + '%' )

	ORDER BY tDis.CFTypeText,
		aDis.ActionTypeText,
		c.ActionDetail,
		c.No
	DROP TABLE #InUseCFCodes

	SELECT @TotalRow = COUNT(1) FROM #AllCFCode  c

	SELECT 
		* 
	FROM #AllCFCode c
	ORDER BY c.CFTypeText,
		c.ActionTypeText,
		c.ActionDetail,
		c.No,
		c.Id
	OFFSET @PageNumber * @PageSize ROWS
	FETCH NEXT @PageSize ROWS ONLY

END
GO
/****** Object:  StoredProcedure [dbo].[API_CFCodes_GetAll]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_CFCodes_GetAll] 
AS
BEGIN

	SELECT
		c.Id,
		c.No AS CFCodeNo,
		c.Name AS CFCodeName
	FROM cmn.CFCodes c
	WHERE c.IsDeleted = 0
	ORDER BY c.No,
		c.Name

END 
GO
/****** Object:  StoredProcedure [dbo].[API_CFCodes_GetDataForKHTC04Report]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_CFCodes_GetDataForKHTC04Report] 
AS
BEGIN

	SELECT
		c.Id,
		c.No AS CFCodeNo,
		c.Name AS CFCodeName
	FROM cmn.CFCodes c
	WHERE c.Type = 'Custom'
		AND CFGroup = 'TMNB'
		AND c.IsDeleted = 0
	ORDER BY c.No,
		c.Name
END 

GO
/****** Object:  StoredProcedure [dbo].[API_CFCodes_GetDataForKHTC05Report]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_CFCodes_GetDataForKHTC05Report] 
AS
BEGIN

	SELECT
		c.Id,
		c.No AS CFCodeNo,
		c.Name AS CFCodeName
	FROM cmn.CFCodes c
	WHERE c.Type = 'Custom'
		AND CFGroup = 'Data'
		AND c.IsDeleted = 0
	ORDER BY c.No,
		c.Name
END 

GO
/****** Object:  StoredProcedure [dbo].[API_CFCodes_GetDataForKHTC06Report]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_CFCodes_GetDataForKHTC06Report] 
AS
BEGIN

	SELECT
		* 
	INTO #MethodConfigs 
	FROM cmn.ConfigTexts 
	WHERE IsDeleted = 0 
		AND ConfigGroup = 'InputParamMethod'

	SELECT
		c.Id,
		c.No AS CFCodeNo,
		c.Name AS CFCodeName,
		cfg.DisplayText  AS InputParamMethod
	FROM cmn.CFCodeMappings m
		INNER JOIN cmn.CFCodes c ON c.No = m.CFCodeNo
		OUTER APPLY (
			SELECT 
				TOP 1 DisplayText  
			FROM #MethodConfigs c
			WHERE c.ConfigValue = m.InputParamMethod
		) AS cfg
	WHERE m.ReportType = 'KHTC06'
		AND m.IsDeleted = 0
		AND c.IsDeleted = 0
	ORDER BY m.SortOrder

	DROP TABLE #MethodConfigs
END 


GO
/****** Object:  StoredProcedure [dbo].[API_CFCodes_GetDataForKHTC06ReportValidation]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_CFCodes_GetDataForKHTC06ReportValidation] 
AS
BEGIN

	SELECT
		* 
	INTO #MethodConfigs 
	FROM cmn.ConfigTexts 
	WHERE IsDeleted = 0 
		AND ConfigGroup = 'InputParamMethod'

	SELECT
		c.Id,
		c.No AS CFCodeNo,
		c.Name AS CFCodeName,
		cfg.DisplayText  AS InputParamMethod
	FROM cmn.CFCodeMappings m
		INNER JOIN cmn.CFCodes c ON c.Id = m.CFCodeId
		OUTER APPLY (
			SELECT 
				TOP 1 DisplayText  
			FROM #MethodConfigs c
			WHERE c.ConfigValue = m.InputParamMethod
		) AS cfg
	WHERE m.ReportType = 'KHTC06'
		AND m.IsDeleted = 0
		AND c.IsDeleted = 0
	ORDER BY m.SortOrder

	SELECT 
		c.Id,
		c.No AS CompanyNo,
		c.Name AS CompanyName
	FROM cmn.Companies c

	DROP TABLE #MethodConfigs
END 


GO
/****** Object:  StoredProcedure [dbo].[API_CFCodes_GetDataForKHTC09Report]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_CFCodes_GetDataForKHTC09Report] 
AS
BEGIN

	SELECT
		c.Id,
		c.No AS CFCodeNo,
		c.Name AS CFCodeName
	FROM cmn.CFCodes c 
	WHERE c.IsDeleted = 0

END 


GO
/****** Object:  StoredProcedure [dbo].[API_CostCenters_GetAll]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_CostCenters_GetAll] 
AS
BEGIN

	SELECT
		* 
	FROM main.CostCenters a
	WHERE a.IsDeleted = 0
	ORDER BY a.SortOrder

END 
GO
/****** Object:  StoredProcedure [dbo].[API_EstimateBusinessResultReport_KT10_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_EstimateBusinessResultReport_KT10_Download]
	@ReportPeriodId uniqueidentifier
AS
	BEGIN
	SET NOCOUNT ON;
	SELECT 	
			SC.No AS ShoppingCenterNo
			,SC.Name AS ShoppingCenterName
			,KT07.CriteriaCode AS ManagementReportNo
			,KT07.CriteriaContent AS ManagementReportName
			,0 AS January
			,0 AS February
			,0 AS March
			,0 AS April
			,0 AS May
			,0 AS June
			,0 AS July
			,0 AS August
			,0 AS September
			,0 AS October
			,0 AS November
			,0 AS December
		FROM [main].[KT07Details] KT07
		INNER JOIN main.TemplateUploads TU on KT07.TemplateUploadId = TU.Id
		CROSS APPLY (SELECT DISTINCT No,Name FROM cmn.ShoppingCentres WHERE IsDeleted =0  ) SC
		WHERE KT07.[CriteriaCode] LIKE 'a%'
			AND TU.Status ='InEffect'
			and KT07.AccountBPC <> 'No'
		ORDER BY SC.No,LEN(KT07.CriteriaCode), KT07.CriteriaCode
END
GO
/****** Object:  StoredProcedure [dbo].[API_EstimateBusinessResultReport_KT10_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_EstimateBusinessResultReport_KT10_Upload]
	
	@ReportPeriodId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;
	
	SELECT  Id
		   ,[No] AS ShoppingCenterNo
	FROM cmn.ShoppingCentres 
	WHERE IsDeleted = 0

END

GO
/****** Object:  StoredProcedure [dbo].[API_EstimateBusinessResultReport_UKQKD01_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_EstimateBusinessResultReport_UKQKD01_Download]
AS
	BEGIN
	SET NOCOUNT ON;

	SELECT
			NULL LevelFormat
			,NULL[Order]
			, NULL BusinessResultNo
			,NULL BusinessResultName
			,NULL AccountableBy
			,NULL Formula
			,NULL 	Ratio
			FROM cmn.ConfigTexts
			WHERE ConfigGroup = 'UKQKDLevelFormat'
		  
END
GO
/****** Object:  StoredProcedure [dbo].[API_EstimateBusinessResultReport_UKQKD01_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		GiangNtt
-- Create date: 2024-08-05
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE  [dbo].[API_EstimateBusinessResultReport_UKQKD01_Upload]	AS

BEGIN

	SELECT 	DisplayText	  AS LevelFormat
		FROM cmn.ConfigTexts
		WHERE ConfigGroup = 'UKQKDLevelFormat'
		ORDER BY ConfigOrder;
	SELECT 	DisplayText	  AS AccountableBy
		FROM cmn.ConfigTexts
		WHERE ConfigGroup = N'UKQKD01AccountableBy'
		ORDER BY ConfigOrder
	SELECT 	DisplayText	  AS Ratio
		FROM cmn.ConfigTexts
		WHERE ConfigGroup = N'UKQKD01Ratio'
		ORDER BY ConfigOrder
END
GO
/****** Object:  StoredProcedure [dbo].[API_EstimateBusinessResultReport_UKQKD02_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_EstimateBusinessResultReport_UKQKD02_Download]
AS
	BEGIN
	SET NOCOUNT ON;

	SELECT
			NULL  LevelFormat
			,NULL [Order]
			, NULL BusinessResultNo
			,NULL BusinessResultName
			,NULL FormulaEstimate
			FROM cmn.ConfigTexts
			WHERE ConfigGroup = 'UKQKDLevelFormat'
		  
END
GO
/****** Object:  StoredProcedure [dbo].[API_EstimateBusinessResultReport_UKQKD02_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		GiangNtt
-- Create date: 2024-08-05
-- Description:	UKQKD01_Upload
-- =============================================
CREATE PROCEDURE  [dbo].[API_EstimateBusinessResultReport_UKQKD02_Upload]	AS

BEGIN

	SELECT 	DisplayText	  AS LevelFormat
		FROM cmn.ConfigTexts
		WHERE ConfigGroup = 'UKQKDLevelFormat'
		ORDER BY ConfigOrder;

END
GO
/****** Object:  StoredProcedure [dbo].[API_EstimateBusinessResultReport_UKQKD03_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_EstimateBusinessResultReport_UKQKD03_Download]
	@ReportPeriodId uniqueidentifier
AS
	BEGIN
	SET NOCOUNT ON;	
	WITH CTE AS (
		SELECT DISTINCT
				D1.BusinessResultNo Code,
				U.COMPONENT Sub_Code
			FROM main.UKQKD01Details D1
				CROSS APPLY [dbo].[udf_ParseFormula] (D1.Formula, default) U
				INNER JOIN main.TemplateUploads TU ON D1.TemplateUploadId = TU.Id
			WHERE TU.Status = 'InEffect'   and D1.BusinessResultNo <> 'b18'
		)
	,CTE2 AS (
		SELECT	DISTINCT
				D.BusinessResultNo
				,D.BusinessResultName
				,M.Sub_Code AS ManagementReportNo
				,KT.CriteriaContent AS ManagementReportName
			FROM main.UKQKD01Details D
				INNER JOIN CTE M  ON D.BusinessResultNo = M.Code
				INNER JOIN main.TemplateUploads TU ON D.TemplateUploadId = TU.Id

				INNER JOIN main.KT07Details KT ON M.Sub_Code = KT.CriteriaCode
				INNER JOIN main.TemplateUploads TU1 ON KT.TemplateUploadId = TU1.Id
			WHERE  Ratio IN (N'Tỷ lệ', N'Tỷ lệ + Số điều chỉnh')
	   		AND M.Sub_Code LIKE 'a%'
			AND TU1.Status = 'InEffect'
			AND TU.Status ='InEffect'
		UNION ALL
		SELECT	'b18' AS  BusinessResultNo
				,N'Tỷ lệ hoa hồng' BusinessResultName
				,'' AS ManagementReportNo
				,'' AS ManagementReportName
	)
	SELECT BusinessResultNo
			,BusinessResultName
			,ManagementReportNo
			,ManagementReportName
			,0 AS January
			,0 AS February
			,0 AS March
			,0 AS April
			,0 AS May
			,0 AS June
			,0 AS July
			,0 AS August
			,0 AS September
			,0 AS October
			,0 AS November
			,0 AS December
		FROM CTE2
		ORDER BY LEN(BusinessResultNo),BusinessResultNo, LEN(ManagementReportNo) , ManagementReportNo

END
GO
/****** Object:  StoredProcedure [dbo].[API_EstimateBusinessResultReport_UKQKD03_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_EstimateBusinessResultReport_UKQKD03_Upload]
	
	@ReportPeriodId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;
	
	SELECT BusinessResultNo
	FROM main.UKQKD01Details

END

GO
/****** Object:  StoredProcedure [dbo].[API_EstimateBusinessResultReport_UKQKD04_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_EstimateBusinessResultReport_UKQKD04_Download]
	@ReportPeriodId uniqueidentifier
AS
	BEGIN
	SET NOCOUNT ON;
	WITH CTE AS (
	SELECT 	N'b18.1' BusinessResultNo
			,N'Doanh thu ký mới' BusinessResultName
	UNION ALL 
	SELECT 	N'b18.2' BusinessResultNo
			,N'Giá trị phân bổ' BusinessResultName
	UNION ALL
	SELECT
			BusinessResultNo
			,BusinessResultName

		FROM main.UKQKD01Details U
			INNER JOIN main.TemplateUploads TU ON U.TemplateUploadId = TU.Id
		WHERE  Ratio IN (N'Số điều chỉnh', N'Tỷ lệ + Số điều chỉnh')
			AND TU.Status = 'InEffect'
			AND BusinessResultNo <>'B18'
	) 
	SELECT 	 BusinessResultNo
			,BusinessResultName
			,0 AS January
			,0 AS February
			,0 AS March
			,0 AS April
			,0 AS May
			,0 AS June
			,0 AS July
			,0 AS August
			,0 AS September
			,0 AS October
			,0 AS November
			,0 AS December
		FROM CTE
		ORDER BY  BusinessResultNo
	
END
GO
/****** Object:  StoredProcedure [dbo].[API_EstimateBusinessResultReport_UKQKD04_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_EstimateBusinessResultReport_UKQKD04_Upload]
	
	@ReportPeriodId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;
	
	SELECT BusinessResultNo
	FROM main.UKQKD01Details
	UNION ALL 
		SELECT 	N'b18.1' BusinessResultNo
	UNION ALL 
	SELECT 	N'b18.2' BusinessResultNo

END

GO
/****** Object:  StoredProcedure [dbo].[API_EstimateBusinessResultReport_UKQKD05_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_EstimateBusinessResultReport_UKQKD05_Download]
	@ReportPeriodId uniqueidentifier
AS
	BEGIN
	SET NOCOUNT ON;
	WITH CTE AS (
		SELECT 	N'' BusinessResultNo
			,N'Số căn' BusinessResultName
		UNION ALL
		SELECT 	N'3' BusinessResultNo
				,N'Doanh thu thuần' BusinessResultName
		UNION ALL 
		SELECT 	N'4' BusinessResultNo
				,N'Giá vốn chuyển nhượng BDS' BusinessResultName
		UNION ALL 
		SELECT 	N'6' BusinessResultNo
				,N'Chi phí bán hàng' BusinessResultName
		UNION ALL 
		SELECT 	N'7' BusinessResultNo
				,N'Chi phí quản lý doanh nghiệp' BusinessResultName
		UNION ALL 
		SELECT 	N'' BusinessResultNo
				,N'EBITDA' BusinessResultName
		UNION ALL 
		SELECT 	N'' BusinessResultNo
				,N'%EBITDA' BusinessResultName

	)
	SELECT 	 '' AS ProjectName
			,BusinessResultNo
			,BusinessResultName
			,0 AS January
			,0 AS February
			,0 AS March
			,0 AS April
			,0 AS May
			,0 AS June
			,0 AS July
			,0 AS August
			,0 AS September
			,0 AS October
			,0 AS November
			,0 AS December
			,0 AS Total
		FROM CTE
END
GO
/****** Object:  StoredProcedure [dbo].[API_EstimateBusinessResultReport_UKQKD05_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_EstimateBusinessResultReport_UKQKD05_Upload]
	
	@ReportPeriodId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;


		SELECT 	N'3' BusinessResultNo
		UNION ALL 
		SELECT 	N'4' BusinessResultNo
		UNION ALL 
		SELECT 	N'6' BusinessResultNo
		UNION ALL 
		SELECT 	N'7' BusinessResultNo

		SELECT 	N'Doanh thu thuần' BusinessResultName
		UNION ALL 
		SELECT 	N'Giá vốn chuyển nhượng BDS' BusinessResultName
		UNION ALL 
		SELECT N'Chi phí bán hàng' BusinessResultName
		UNION ALL 
		SELECT N'Chi phí quản lý doanh nghiệp' BusinessResultName


END

GO
/****** Object:  StoredProcedure [dbo].[API_EstimateBusinessResultReport_UKQKD06_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_EstimateBusinessResultReport_UKQKD06_Download]
	@ReportPeriodId uniqueidentifier
AS
	BEGIN
	SET NOCOUNT ON;
	WITH CTE AS (
		SELECT 	N'' BusinessResultNo
		,N'Tổng số căn (Số ƯKQKD)' BusinessResultName
		UNION ALL
		SELECT 	N'b54' BusinessResultNo
				,N'Doanh thu KPTM (Số ƯKQKD)' BusinessResultName
		UNION ALL 
		SELECT 	N'b55' BusinessResultNo
				,N'Giá vốn KPTM (Số ƯKQKD)' BusinessResultName
	)
	SELECT 	BusinessResultNo
			,BusinessResultName
			,0 AS January
			,0 AS February
			,0 AS March
			,0 AS April
			,0 AS May
			,0 AS June
			,0 AS July
			,0 AS August
			,0 AS September
			,0 AS October
			,0 AS November
			,0 AS December
		FROM CTE
END
GO
/****** Object:  StoredProcedure [dbo].[API_EstimateBusinessResultReport_UKQKD06_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_EstimateBusinessResultReport_UKQKD06_Upload]
	@ReportPeriodId uniqueidentifier
AS
	BEGIN
	SET NOCOUNT ON;
		SELECT 	N'b54' BusinessResultNo
		UNION ALL 
		SELECT 	N'b55' BusinessResultNo


		SELECT N'Doanh thu KPTM' BusinessResultName
		UNION ALL 
		SELECT 	N'Giá vốn KPTM' BusinessResultName

END
GO
/****** Object:  StoredProcedure [dbo].[API_EstimateBusinessResultReport_UKQKD07_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_EstimateBusinessResultReport_UKQKD07_Download]
	@ReportPeriodId uniqueidentifier
AS
	BEGIN
	SET NOCOUNT ON;
	WITH CTE AS (
		SELECT 	N'c4' BusinessResultNo
				,N'Hỗ trợ gian hàng' BusinessResultName
	)
	SELECT 	BusinessResultNo
			,BusinessResultName
			,0 AS January
			,0 AS February
			,0 AS March
			,0 AS April
			,0 AS May
			,0 AS June
			,0 AS July
			,0 AS August
			,0 AS September
			,0 AS October
			,0 AS November
			,0 AS December
		FROM CTE
END
GO
/****** Object:  StoredProcedure [dbo].[API_EstimateBusinessResultReport_UKQKD07_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_EstimateBusinessResultReport_UKQKD07_Upload]
	@ReportPeriodId uniqueidentifier
AS
	BEGIN
	SET NOCOUNT ON;
		SELECT 	N'c4' BusinessResultNo

		SELECT N'Hỗ trợ gian hàng' BusinessResultName
END
GO
/****** Object:  StoredProcedure [dbo].[API_EstimateBusinessResultReport_UKQKD08_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_EstimateBusinessResultReport_UKQKD08_Download]
	@ReportPeriodId uniqueidentifier
AS
	BEGIN
	SET NOCOUNT ON;
	WITH CTE AS (
		SELECT	'b63' AS BusinessResultNo
				,N'Thu nhập tài chính' AS BusinessResultName
		UNION ALL
		SELECT	'b64' AS BusinessResultNo
				,N'Chi phí tài chính' AS BusinessResultName
		UNION ALL
		SELECT	'b65' AS BusinessResultNo
				,N'Thu nhập khác' AS BusinessResultName
	)
	SELECT 	BusinessResultNo
			,BusinessResultName
			,0 AS January
			,0 AS February
			,0 AS March
			,0 AS April
			,0 AS May
			,0 AS June
			,0 AS July
			,0 AS August
			,0 AS September
			,0 AS October
			,0 AS November
			,0 AS December
		FROM CTE
END
GO
/****** Object:  StoredProcedure [dbo].[API_EstimateBusinessResultReport_UKQKD08_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_EstimateBusinessResultReport_UKQKD08_Upload]
	@ReportPeriodId uniqueidentifier
AS
	BEGIN
	SET NOCOUNT ON;
	SELECT	DISTINCT	BusinessResultNo
		FROM main.UKQKD01Details
			WHERE BusinessResultNo IN ('b63','b64','b65')

END
GO
/****** Object:  StoredProcedure [dbo].[API_Features_GetAllUserFeatureRole]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE   PROCEDURE [dbo].[API_Features_GetAllUserFeatureRole] 
AS
BEGIN

	SELECT 
		g.Id AS UserGroupId,
		g.IsAdmin,
		rules.Name AS FeatureName,
		rules.FeatureRoles
	FROM idt.UserGroups g
		OUTER APPLY 
		(
			SELECT 
				f.Name,
				m.SortOrder AS ModuleOrder,
				f.SortOrder,
				REPLACE(REPLACE(CASE
					WHEN g.IsAdmin = 1 THEN 'View,'
					WHEN gf.ViewPermission IS NULL OR gf.ViewPermission = 'None' THEN ','
					ELSE 'View,'
				END +
				CASE
					WHEN g.IsAdmin = 1 THEN 'Create,'
					WHEN gf.CreatePermission IS NULL OR gf.CreatePermission = 'None' THEN ','
					ELSE 'Create,'
				END +
				CASE
					WHEN g.IsAdmin = 1 THEN 'Manager,'
					WHEN gf.ManagerPermission IS NULL OR gf.ManagerPermission = 'None' THEN ''
					ELSE 'Manager,'
				END +
				CASE
					WHEN g.IsAdmin = 1 THEN 'Approve,'
					WHEN gf.ApprovePermission IS NULL OR gf.ApprovePermission = 'None' THEN ','
					ELSE 'Approve,'
				END +
				CASE
					WHEN g.IsAdmin = 1 THEN 'Other'
					WHEN gf.OtherPermission IS NULL OR gf.OtherPermission = 'None' THEN ','
					ELSE 'Other'
				END, ',,,' , ',,'), ',,' , ',') AS FeatureRoles
			FROM idt.Features f
				INNER JOIN idt.Modules m ON m.Id = f.ModuleId
					AND m.IsDeleted = 0
				LEFT JOIN idt.UserGroupFeatures gf ON  gf.UserGroupId = g.Id
					AND gf.FeatureId = f.Id
			WHERE f.IsDeleted = 0
		) AS rules
	WHERE g.IsDeleted = 0
	ORDER BY g.CreatedAt,
		g.Name,
		rules.ModuleOrder,
		rules.SortOrder

END 
GO
/****** Object:  StoredProcedure [dbo].[API_GetDataForKHTC04ReportValidation]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_GetDataForKHTC04ReportValidation] 
AS
BEGIN

	SELECT
		c.Id,
		c.No AS CFCodeNo,
		c.Name AS CFCodeName
	FROM cmn.CFCodes c
	WHERE c.Type = 'Custom'
		AND CFGroup = 'TMNB'
		AND c.IsDeleted = 0
	ORDER BY c.No,
		c.Name

	SELECT 
		c.Id,
		c.No AS CompanyNo, 
		c.Name AS CompanyName
	FROM cmn.Companies c
	WHERE IsDeleted = 0

END 


GO
/****** Object:  StoredProcedure [dbo].[API_GetDataForKHTC07ReportValidation]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_GetDataForKHTC07ReportValidation] 
AS
BEGIN

	SELECT 
		s.Id,
		s.No AS ShoppingCentreNo,
		s.Name AS ShoppingCentreName
	FROM cmn.ShoppingCentres s
	WHERE IsDeleted = 0

	SELECT
		c.Id,
		c.No AS CFCodeNo,
		c.Name AS CFCodeName
	FROM cmn.CFCodes c
	WHERE c.IsDeleted = 0

END 


GO
/****** Object:  StoredProcedure [dbo].[API_GetDataForKHTC08ReportValidation]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE  PROCEDURE [dbo].[API_GetDataForKHTC08ReportValidation] 
AS
BEGIN

	SELECT 
		s.Id,
		s.No AS ShoppingCentreNo,
		s.Name AS ShoppingCentreName
	FROM cmn.ShoppingCentres s
	WHERE IsDeleted = 0

	SELECT
		c.Id,
		c.No AS CFCodeNo,
		c.Name AS CFCodeName
	FROM cmn.CFCodes c
	WHERE c.IsDeleted = 0

END 


GO
/****** Object:  StoredProcedure [dbo].[API_GetDataForKHTC11ReportValidation]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_GetDataForKHTC11ReportValidation] 
@ReportPeriodId uniqueidentifier
AS
BEGIN

	SELECT
		c.Id,
		c.No AS CFCodeNo,
		c.Name AS CFCodeName
	FROM cmn.CFCodes c
	WHERE c.IsDeleted = 0

END 


GO
/****** Object:  StoredProcedure [dbo].[API_KHTC10Details_GetAllInEffect]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[API_KHTC10Details_GetAllInEffect] 
	@ReportPeriodId UNIQUEIDENTIFIER
AS
BEGIN

	DECLARE @TemplateUploadId UNIQUEIDENTIFIER
	SELECT TOP 1 
		@TemplateUploadId = tu.Id
    FROM main.TemplateUploads tu
    WHERE tu.IsDeleted = 0
		AND tu.Status = 'InEffect'
		AND tu.Type = 'KHTC10'
		AND tu.ReportPeriodId = @ReportPeriodId
	ORDER BY tu.ConfirmedAt DESC

	SELECT
		d.*
	FROM  main.KHTC10Details d
	WHERE d.IsDeleted = 0
		AND d.TemplateUploadId = @TemplateUploadId
END
GO
/****** Object:  StoredProcedure [dbo].[API_KHTC11Details_GetAllInEffect]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[API_KHTC11Details_GetAllInEffect] 
	@ReportPeriodId UNIQUEIDENTIFIER
AS
BEGIN

	DECLARE @TemplateUploadId UNIQUEIDENTIFIER
	SELECT TOP 1 
		@TemplateUploadId = tu.Id
    FROM main.TemplateUploads tu
    WHERE tu.IsDeleted = 0
		AND tu.Status = 'InEffect'
		AND tu.Type = 'KHTC11'
		AND tu.ReportPeriodId = @ReportPeriodId
	ORDER BY tu.ConfirmedAt DESC

	SELECT
		d.*
	FROM  main.KHTC11Details d
	WHERE d.IsDeleted = 0
		AND d.TemplateUploadId = @TemplateUploadId
END
GO
/****** Object:  StoredProcedure [dbo].[API_KT02Details_GetAllInEffect]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[API_KT02Details_GetAllInEffect] 
AS
BEGIN

	SELECT
		kt02.*
	FROM  main.KT02Details kt02
		OUTER APPLY (SELECT TOP 1 tu.*
                    FROM main.TemplateUploads tu
                    WHERE tu.IsDeleted = 0
						AND tu.Status = 'InEffect'
						AND tu.Type = 'KT02'
                    ORDER BY tu.ConfirmedAt DESC) AS tu
	WHERE kt02.IsDeleted = 0
		AND tu.Id = kt02.TemplateUploadId

END
GO
/****** Object:  StoredProcedure [dbo].[API_KT03Details_GetAllInEffect]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[API_KT03Details_GetAllInEffect] 
AS
BEGIN

	SELECT
		kt03.*
	FROM  main.KT03Details kt03
		OUTER APPLY (SELECT TOP 1 tu.*
                    FROM main.TemplateUploads tu
                    WHERE tu.IsDeleted = 0
						AND tu.Status = 'InEffect'
						AND tu.Type = 'KT03'
                    ORDER BY tu.ConfirmedAt DESC) AS tu
	WHERE kt03.IsDeleted = 0
		AND tu.Id = kt03.TemplateUploadId

END 
GO
/****** Object:  StoredProcedure [dbo].[API_KT04Details_GetAllInEffect]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[API_KT04Details_GetAllInEffect] 
AS
BEGIN

	SELECT
		kt04.*
	FROM  main.KT04Details kt04
		OUTER APPLY (SELECT TOP 1 tu.*
                    FROM main.TemplateUploads tu
                    WHERE tu.IsDeleted = 0
						AND tu.Status = 'InEffect'
						AND tu.Type = 'KT04'
                    ORDER BY tu.ConfirmedAt DESC) AS tu
	WHERE kt04.IsDeleted = 0
		AND tu.Id = kt04.TemplateUploadId
	UNION ALL
	SELECT	NULL  Id
			,'' IsDeleted
			,NULL [CreatedAt]
			,NULL[CreatedBy]
			,'' [Name]
			,'' [ClosedAtRequest]
			,'' [VCRSupport]
			,'' [AccumulatedClosedAtRequest]
			, ''[AccumulatedVCRSupport]
			,NULL [TemplateUploadId]
		FROM cmn.ConfigTexts
		WHERE ConfigGroup LIKE 'HTGH%'

END 
GO
/****** Object:  StoredProcedure [dbo].[API_KT05Details_GetAllInEffect]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_KT05Details_GetAllInEffect] 
AS
BEGIN

	SELECT
		dt.*
	FROM  main.KT05Details dt
		OUTER APPLY (
			SELECT 
				TOP 1 t.*
			FROM main.TemplateUploads t
            WHERE t.IsDeleted = 0
				AND t.Status = 'InEffect'
				AND t.Type = 'KT05'
			ORDER BY t.ConfirmedAt DESC
		) AS tu
	WHERE dt.IsDeleted = 0
		AND tu.Id = dt.TemplateUploadId
	UNION ALL
	SELECT	NULL  Id
			,'' IsDeleted
			,NULL [CreatedAt]
			,NULL[CreatedBy]
			,''  [Year]
			,''   [CompletedYear]
			,''  [Month]
			,'' [Discount]
			, ''	 [CompletedAppendix]
			,NULL [TemplateUploadId]
		FROM cmn.ConfigTexts
		WHERE ConfigGroup LIKE 'HTGH%'

END
GO
/****** Object:  StoredProcedure [dbo].[API_KT07Details_GetAllInEffect]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[API_KT07Details_GetAllInEffect] 
AS
BEGIN

	SELECT
		kt07.*
	FROM  main.KT07Details kt07
		OUTER APPLY (SELECT TOP 1 tu.*
                    FROM main.TemplateUploads tu
                    WHERE tu.IsDeleted = 0
						AND tu.Status = 'InEffect'
						AND tu.Type = 'KT07'
                    ORDER BY tu.ConfirmedAt DESC) AS tu
	WHERE kt07.IsDeleted = 0
		AND tu.Id = kt07.TemplateUploadId

END 
GO
/****** Object:  StoredProcedure [dbo].[API_KT11Details_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[API_KT11Details_Download]
AS			
		WITH CTE AS (
			SELECT	SA.Name
					,SA.AccountableBy
					, RANK () OVER (ORDER BY TU.Version DESC) Rank_Version
				FROM main.SA02Details SA
					INNER JOIN main.TemplateUploads TU ON SA.TemplateUploadId = TU.Id
					INNER JOIN cmn.ReportPeriods RP ON TU.ReportPeriodId = RP.Id
				WHERE TU.Status = 'InEffect' AND SA.AccountableBy = N'Nhóm kinh doanh'
					AND SA.Name IS NOT NULL
		)
		SELECT	No
				,Name
				,'' AS BusinessStaff
				,'TTTM' AS 	AccountableBy
			FROM cmn.ShoppingCentres
			WHERE IsDeleted = 0
		UNION ALL
		SELECT '' As No
				,'' AS Name
				,Name AS BusinessStaff
				,AccountableBy
			FROM CTE
			WHERE Rank_Version = 1




GO
/****** Object:  StoredProcedure [dbo].[API_KT11Details_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[API_KT11Details_Upload]
AS
BEGIN  
	SELECT No
		FROM cmn.ShoppingCentres
		WHERE IsDeleted = 0;
	SELECT T.Name AS BusinessStaff
		FROM (SELECT	SA.Name
					,SA.AccountableBy
					, RANK () OVER (ORDER BY TU.Version DESC) Rank_Version
				FROM main.SA02Details SA
					INNER JOIN main.TemplateUploads TU ON SA.TemplateUploadId = TU.Id
					INNER JOIN cmn.ReportPeriods RP ON TU.ReportPeriodId = RP.Id
				WHERE TU.Status = 'InEffect' AND SA.AccountableBy = N'Nhóm kinh doanh'
					AND SA.Name IS NOT NULL) T
		WHERE T.Rank_Version =1	;
	SELECT 	DisplayText	AS AccountableBy
		FROM cmn.ConfigTexts
		WHERE ConfigGroup = 'KT11Type'	;
END
GO
/****** Object:  StoredProcedure [dbo].[API_KT12Details_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[API_KT12Details_Download]
AS		
		SELECT	1 AS STT,
			'A'	AS [Order]
			, N'Phân loại theo nhóm thu nợ'	AS Description
		UNION ALL
		SELECT 2 AS STT,
			'1'	AS [Order]
			, N'Nhóm xanh'	AS Description
		UNION ALL
		SELECT 3 AS STT,
			'2'	AS [Order]
			, N'Nhóm vàng'	AS Description
		UNION ALL
		SELECT	4 AS STT,
			'3'	AS [Order]
			, N'Nhóm Đỏ 1 - khách đang hoạt động, có nợ trên 3 tháng'	AS Description
		UNION ALL
		SELECT 5 AS STT,
			'4'	AS [Order]
			, N'Nhóm Đỏ 2 - khách có nguy cơ thanh lý'	AS Description
		UNION ALL
		SELECT	6 AS STT,
			'5'	AS [Order]
			, N'Nhóm Đỏ 3 - khách thanh lý'	AS Description
		UNION ALL
		SELECT	7 AS STT,
			'B'	AS [Order]
			, N'Tổng toàn chuỗi'	AS Description
		UNION ALL
		SELECT	8 AS STT,
			'B.1'	AS [Order]
			, N'Khách còn hoạt động trên hệ thống'	AS Description
		UNION ALL
		SELECT 9 AS STT,
			'1'	AS [Order]
			, N'Kế toán theo dõi'	AS Description
		UNION ALL
		SELECT 10 AS STT,
			'2'	AS [Order]
			, N'Nhóm KDQC'	AS Description
		UNION ALL
		SELECT 11 AS STT,
			'2.1'	AS [Order]
			, N'Nhóm xanh'	AS Description
		UNION ALL
		SELECT 12 AS STT,
			'2.2'	AS [Order]
			, N'Nhóm vàng'	AS Description
		UNION ALL
		SELECT 13 AS STT,
			'2.3'	AS [Order]
			, N'Nhóm đỏ'	AS Description
		UNION ALL
		SELECT 14 AS STT,
			'3'	AS [Order]
			, N'Nhóm KS chặt'	AS Description
		UNION ALL
		SELECT 15 AS STT,
			'3.1'	AS [Order]
			, N'Nhóm xanh'	AS Description
		UNION ALL
		SELECT 16 AS STT,
			'3.2'	AS [Order]
			, N'Nhóm vàng'	AS Description
		UNION ALL
		SELECT 17 AS STT,
			'3.3'	AS [Order]
			, N'Nhóm Đỏ 1 - khách đang hoạt động, có nợ trên 3 tháng'	AS Description
		UNION ALL
		SELECT 18 AS STT,
			'3.4'	AS [Order]
			, N'Nhóm Đỏ 2 - khách có nguy cơ thanh lý'	AS Description
		UNION ALL
		SELECT 19 AS STT,
			'3.5'	AS [Order]
			, N'Nhóm Đỏ 3 - khách thanh lý (**)'	AS Description
		UNION ALL
		SELECT 20 AS STT,
			'4'	AS [Order]
			, N'Nhóm BQL'	AS Description
		UNION ALL
		SELECT 21 AS STT,
			'4.1'	AS [Order]
			, N'Nhóm vàng'	AS Description
		UNION ALL
		SELECT 22 AS STT,
			'4.2'	AS [Order]
			, N'Nhóm Đỏ 1 - khách đang hoạt động, có nợ trên 3 tháng'	AS Description
		UNION ALL
		SELECT	23 AS STT,
			'4.3'	AS [Order]
			, N'Nhóm Đỏ 2 - khách có nguy cơ thanh lý'	AS Description
		UNION ALL
		SELECT	24 AS STT,
			'4.4'	AS [Order]
			, N'Nhóm Đỏ 3 - khách thanh lý (**)'	AS Description
		UNION ALL
		SELECT 25 AS STT,
			'B.2'	AS [Order]
			, N'Khách đã thanh lý hẳn trên toàn hệ thống (nhóm Đỏ 3)'	AS Description
		UNION ALL
		SELECT 26 AS STT,
			'1'	AS [Order]
			, N'Khách thuê'	AS Description
		UNION ALL
		SELECT 27 AS STT,
			'2'	AS [Order]
			, N'Shophouse Dừng CCDV'	AS Description
		UNION ALL
		SELECT 28 AS STT,
			'3'	AS [Order]
			, N'Khách KDQC'	AS Description
		UNION ALL
		SELECT 29 AS STT,
			'C'	AS [Order]
			, N'Phân theo Vùng (Khách còn HĐ trên hệ thống)'	AS Description
		UNION ALL
		SELECT 30 AS STT,
			'D'	AS [Order]
			, N'Top 6 chuỗi nợ lớn'	AS Description
		UNION ALL
		SELECT 31 AS STT,
			'D.1'	AS [Order]
			, ''	AS Description
		UNION ALL
		SELECT 32 AS STT,
			'D.2'	AS [Order]
			, ''	AS Description
		UNION ALL
		SELECT 33 AS STT,
			'D.3'	AS [Order]
			, ''	AS Description
		UNION ALL
		SELECT 34 AS STT,
			'D.4'	AS [Order]
			, ''	AS Description
		UNION ALL
		SELECT 35 AS STT,
			'D.5'	AS [Order]
			, ''	AS Description
		UNION ALL
		SELECT	36 AS STT,
			'D.6'	AS [Order]
			, ''	AS Description

GO
/****** Object:  StoredProcedure [dbo].[API_KT13Details_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[API_KT13Details_Upload]
--@ReportPeriodId uniqueidentifier
AS
BEGIN
	SELECT 	DISTINCT CUSTOMER_NO AS CustomerNo
		FROM dwh.sy_Dim_Debt
END
GO
/****** Object:  StoredProcedure [dbo].[API_KT14Details_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[API_KT14Details_Upload]	 
AS
BEGIN 
	SELECT 	C.Id
			,No 
		FROM cmn.ShoppingCentres  C
		WHERE IsDeleted = 0	;
	SELECT DISTINCT DisplayText AS ContractType
		FROM cmn.ConfigTexts
		WHERE ConfigGroup ='KT14ContractType';

	SELECT DISTINCT DisplayText AS RenvenueSharing
		FROM cmn.ConfigTexts
		WHERE ConfigGroup ='KT14RevenueType'
END
GO
/****** Object:  StoredProcedure [dbo].[API_NS01Details_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_NS01Details_Download] 
	--@ReportPeriodId uniqueidentifier

AS
BEGIN

	SELECT DISTINCT No 
			,Name
			,CC.CostCtr AS CostCenterNo
			,CC.Description AS CostCenterName
	FROM  cmn.ShoppingCentres sc
		INNER JOIN main.CostCenters cc ON SC.No	 = LEFT(CC.CostCtr,6)
	WHERE sc.IsDeleted = 0	 AND CC.IsDeleted = 0
	ORDER BY sc.No

END
GO
/****** Object:  StoredProcedure [dbo].[API_NS01Details_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_NS01Details_Upload] 
	--@ReportPeriodId uniqueidentifier

AS
BEGIN

	SELECT DISTINCT No 
			
		FROM  cmn.ShoppingCentres sc
		WHERE sc.IsDeleted =0 
		ORDER BY sc.No	;

	SELECT DISTINCT CostCtr CostCenterNo 
			
		FROM  main.CostCenters sc
		WHERE sc.IsDeleted =0 
		ORDER BY sc.CostCtr	 ;

END
GO
/****** Object:  StoredProcedure [dbo].[API_NS03Details_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_NS03Details_Download] 
	--@ReportPeriodId uniqueidentifier

AS
BEGIN
	WITH Cte AS (
		SELECT '1' AS [Order],
				N'Số lượng nhân sự bq/tháng (thực tế)' AS Content
				,1 AS STT
		UNION ALL
		SELECT '2' AS [Order],
				N'Số lượng nghỉ/tháng theo cấp' AS Content
				,2 AS STT
		UNION ALL
		SELECT '' AS [Order],
				N'Tỷ lệ %' AS Content
				,3 AS STT
		UNION ALL
		SELECT '3' AS [Order],
				N'Phân loại QĐ nghỉ' AS Content
				,4 AS STT
		UNION ALL
		SELECT 'a' AS [Order],
				N'Số nghỉ chủ động' AS Content
				,5 AS STT
		UNION ALL
		SELECT '' AS [Order],
				N'Tỷ lệ %' AS Content
				,6 AS STT
		UNION ALL
		SELECT 'b' AS [Order],
				N'Số nghỉ bị động' AS Content
				,7 AS STT
		UNION ALL
		SELECT '' AS [Order],
				N'Tỷ lệ %' AS Content
				,8 AS STT
		UNION ALL
		SELECT 'c' AS [Order],
				N'Điều chuyển 3 bên' AS Content
				,9 AS STT
		UNION ALL
		SELECT '' AS [Order],
				N'Tỷ lệ %' AS Content
				,10 AS STT
	)
	SELECT 	STT
			,[Order] 
			,Content
		FROM Cte
		ORDER BY STT ASC

END
GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_AN01_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_AN01_Download]
	@UserId uniqueidentifier,
	@ReportPeriodId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;


	IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	BEGIN
		SELECT 
		  AN1.[MA_TTTM] ShoppingCenterNo
		  ,AN1.[TEN_TTTM] ShoppingCenterName
		  ,AN1.[SO_LUOT_XE_THUE_BAO_XE_O_TO] TurnOfCharteredCar
		  ,AN1.[SO_LUOT_XE_THUE_BAO_XE_MAY] TurnOfCharteredMotor
		  ,AN1.[SO_LUOT_XE_THUE_BAO_XE_DAP] TurnOfCharteredBike
		  ,AN1.[SO_SLOT_XE_THEO_QUY_HOACH_XE_O_TO] NumberOfCarSlotAsPlan
		  ,AN1.[SO_SLOT_XE_THEO_QUY_HOACH_XE_MAY] NumberOfMotorSlotAsPlan
		  ,AN1.[SO_SLOT_XE_THEO_QUY_HOACH_XE_DAP] NumberOfBikeSlotAsPlan
		  ,AN1.[SO_LUONG_THE_TU_XE_O_TO] CarMagneticCard
		  ,AN1.[SO_LUONG_THE_TU_XE_MAY] MotorMagneticCard
		  ,AN1.[SO_LUONG_THE_TU_XE_DAP] BikeMagneticCard
		  ,AN1.[SO_LUONG_VE_GIAY_XE_O_TO] CarTicket
		  ,AN1.[SO_LUONG_VE_GIAY_XE_MAY] MotorTicket
		  ,AN1.[SO_LUONG_VE_GIAY_XE_DAP] BikeTicket	  
	  FROM [dwh].[sy_V_BCVH_IMPORT_AN1] AN1
	END
	ELSE
	BEGIN
		SELECT 
		  AN1.[MA_TTTM] ShoppingCenterNo
		  ,AN1.[TEN_TTTM] ShoppingCenterName
		  ,AN1.[SO_LUOT_XE_THUE_BAO_XE_O_TO] TurnOfCharteredCar
		  ,AN1.[SO_LUOT_XE_THUE_BAO_XE_MAY] TurnOfCharteredMotor
		  ,AN1.[SO_LUOT_XE_THUE_BAO_XE_DAP] TurnOfCharteredBike
		  ,AN1.[SO_SLOT_XE_THEO_QUY_HOACH_XE_O_TO] NumberOfCarSlotAsPlan
		  ,AN1.[SO_SLOT_XE_THEO_QUY_HOACH_XE_MAY] NumberOfMotorSlotAsPlan
		  ,AN1.[SO_SLOT_XE_THEO_QUY_HOACH_XE_DAP] NumberOfBikeSlotAsPlan
		  ,AN1.[SO_LUONG_THE_TU_XE_O_TO] CarMagneticCard
		  ,AN1.[SO_LUONG_THE_TU_XE_MAY] MotorMagneticCard
		  ,AN1.[SO_LUONG_THE_TU_XE_DAP] BikeMagneticCard
		  ,AN1.[SO_LUONG_VE_GIAY_XE_O_TO] CarTicket
		  ,AN1.[SO_LUONG_VE_GIAY_XE_MAY] MotorTicket
		  ,AN1.[SO_LUONG_VE_GIAY_XE_DAP] BikeTicket	  
	  FROM [dwh].[sy_V_BCVH_IMPORT_AN1] AN1
		INNER JOIN [dbo].[udtf_GetManagementShoppingCenters](@UserId) S ON AN1.MA_TTTM = S.No	 
	END
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_AN01_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_AN01_Upload]
	
	@UserId uniqueidentifier,
	@ReportPeriodId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;


	IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	BEGIN
	
	  SELECT 	Id
				,[No] AS ShoppingCenterNo
			FROM cmn.ShoppingCentres 
			WHERE IsDeleted = 0
	END
	ELSE
	BEGIN
	
		SELECT 	Id
			,[No] AS ShoppingCenterNo
			FROM IERP_BI_WEBPORTAL.[dbo].[udtf_GetManagementShoppingCenters](@UserId)
	END
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_AN02_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_AN02_Download]
	@UserId uniqueidentifier

AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	
	IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	BEGIN
		SELECT 
		  AN2.[MA_TTTM] ShoppingCenterNo
		  ,AN2.[TEN_TTTM] ShoppingCenterName
		  ,AN2.[SO_HOP_DONG] ContractNo
		  ,AN2.LOAI_VE TicketType
		  ,AN2.[GIA_TIEN] Price
		  ,AN2.[SO_LUONG_TINH_DOANH_THU] VehicleNoToGetRevenue
		  ,AN2.[THANH_TIEN] Revenue
		  ,AN2.[SO_LUONG_VE_AM] NegativeTicketNumber
		  ,AN2.[SO_TIEN_VE_AM] NegativeTicketRevenue
		  ,AN2.[SO_TIEN_THUA] RemainRevenue
		  ,AN2.[SO_TIEN_MAT_GAY] LossRevenue
		  ,AN2.[SO_TIEN_CK] QRcodeRevenue
		  ,AN2.[TIEN_MAT] CashRevenue 
	  FROM [dwh].[sy_V_BCVH_IMPORT_AN2] AN2
	  ORDER BY ShoppingCenterNo, TicketType
	  SELECT distinct TicketType  FROM main.AN03Details
	  WHERE IsDeleted = 0
	END
	ELSE
	BEGIN
		SELECT 
		  AN2.[MA_TTTM] ShoppingCenterNo
		  ,AN2.[TEN_TTTM] ShoppingCenterName
		  ,AN2.[SO_HOP_DONG] ContractNo
		  ,AN2.[LOAI_VE] TicketType
		  ,AN2.[GIA_TIEN] Price
		  ,AN2.[SO_LUONG_TINH_DOANH_THU] VehicleNoToGetRevenue
		  ,AN2.[THANH_TIEN] Revenue
		  ,AN2.[SO_LUONG_VE_AM] NegativeTicketNumber
		  ,AN2.[SO_TIEN_VE_AM] NegativeTicketRevenue
		  ,AN2.[SO_TIEN_THUA] RemainRevenue
		  ,AN2.[SO_TIEN_MAT_GAY] LossRevenue
		  ,AN2.[SO_TIEN_CK] QRcodeRevenue
		  ,AN2.[TIEN_MAT] CashRevenue 
		FROM [dwh].[sy_V_BCVH_IMPORT_AN2] AN2
		INNER JOIN [dbo].[udtf_GetManagementShoppingCenters](@UserId) S ON AN2.MA_TTTM = S.No
		
		ORDER BY MA_TTTM, LOAI_VE;
		SELECT distinct TicketType  FROM main.AN03Details
		WHERE IsDeleted = 0
		
	END
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_AN02_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_AN02_Upload]
	
	@UserId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;


	IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	BEGIN
	
		SELECT 	Id
				,[No] AS ShoppingCenterNo
			FROM cmn.ShoppingCentres 
			WHERE IsDeleted = 0
		SELECT DISTINCT TicketType
			FROM main.AN03Details
			WHERE IsDeleted = 0
	
	END
	ELSE
	BEGIN
	
		SELECT 	Id
			,[No] AS ShoppingCenterNo
			FROM IERP_BI_WEBPORTAL.[dbo].[udtf_GetManagementShoppingCenters](@UserId)
		SELECT DISTINCT TicketType
			FROM main.AN03Details
			WHERE IsDeleted = 0
	END
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_CAPEX01_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_CAPEX01_Download]
	@ReportPeriodId uniqueidentifier
  	,@UserId uniqueidentifier

AS
BEGIN
	SET NOCOUNT ON;
	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;
	IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	BEGIN
		WITH cte1 AS (
			SELECT TOP 1  Month 
			FROM main.CAPEX01Details CP
				INNER JOIN main.TemplateUploads TU ON CP.TemplateUploadId = TU.Id
				INNER JOIN cmn.ReportPeriods R ON TU.ReportPeriodId = R.Id

			WHERE Year = @Year AND Month <= @Month
			ORDER BY Month DESC
		)
		,CTE2 AS (
			SELECT CP.ShoppingCenterNo
				,ShoppingCenterName
				,BudgetGroup
				,Department
				,ImplementContent
				,BrowsingStatus
				,OptimizedCost
				,CompletionDate
				,ProgressEvaluation
				,CausesOrSuggestions
				,CauseGroup
				,ContinueDepartment
				,ProposedCompletedDate
				,ImplementDate
				, R.Month
			FROM main.CAPEX01Details  CP
				INNER JOIN main.TemplateUploads TU ON CP.TemplateUploadId = TU.Id
				INNER JOIN cmn.ReportPeriods R ON TU.ReportPeriodId = R.Id
				INNER JOIN cte1 ON R.Month = cte1.Month
			  
		)
		SELECT DISTINCT 
			CP.MA_TTTM ShoppingCenterNo
			,CP.TEN_TTTM ShoppingCenterName
			,CP2.BudgetGroup
			,CP2.Department
			,CP2.ImplementContent
			,CP1.BrowsingStatus
			,CP1.OptimizedCost
			,FORMAT(CP1.ImplementDate,'dd/MM/yyyy') ImplementDate
			,FORMAT(CP1.CompletionDate,'dd/MM/yyyy') CompletionDate
			,CP1.ProgressEvaluation
			,CP1.CausesOrSuggestions
			,CP1.CauseGroup
			,CP1.ContinueDepartment
			,FORMAT(CP1.ProposedCompletedDate,'dd/MM/yyyy') ProposedCompletedDate
		FROM dwh.sy_V_BCVH_IMPORT_CAPEX1 cp
			INNER JOIN main.CAPEX02Details CP2 ON CP.MA_TTTM = CP2.ShoppingCenterNo
			LEFT JOIN CTE2 CP1  ON CP.MA_TTTM = CP1.ShoppingCenterNo 
		WHERE 
		YEAR(CP2.ImplementDate) = @Year
		AND MONTH(CP2.ImplementDate) <= @Month

   END
   ELSE
   BEGIN
   WITH cte1 AS (
			SELECT TOP 1 Month 
			FROM main.CAPEX01Details CP
				INNER JOIN main.TemplateUploads TU ON CP.TemplateUploadId = TU.Id
				INNER JOIN cmn.ReportPeriods R ON TU.ReportPeriodId = R.Id

			WHERE Year = @Year AND Month <= @Month
			ORDER BY Month DESC
		)
		,CTE2 AS (
			SELECT  CP.ShoppingCenterNo
				,ShoppingCenterName
				,BudgetGroup
				,Department
				,ImplementContent
				,BrowsingStatus
				,OptimizedCost
				,CompletionDate
				,ProgressEvaluation
				,CausesOrSuggestions
				,CauseGroup
				,ContinueDepartment
				,ProposedCompletedDate
				,ImplementDate
				, R.Month 
			FROM main.CAPEX01Details  CP
				INNER JOIN main.TemplateUploads TU ON CP.TemplateUploadId = TU.Id
				INNER JOIN cmn.ReportPeriods R ON TU.ReportPeriodId = R.Id
				INNER JOIN cte1 ON R.Month = cte1.Month
			  
		)
		SELECT 	DISTINCT
			CP.MA_TTTM ShoppingCenterNo
			,CP.TEN_TTTM ShoppingCenterName
			,CP2.BudgetGroup
			,CP2.Department
			,CP2.ImplementContent
			,CP1.BrowsingStatus
			,CP1.OptimizedCost
			,FORMAT(CP1.ImplementDate,'dd/MM/yyyy') AS ImplementDate
			,FORMAT(CP1.CompletionDate,'dd/MM/yyyy') AS CompletionDate
			,CP1.ProgressEvaluation
			,CP1.CausesOrSuggestions
			,CP1.CauseGroup
			,CP1.ContinueDepartment
			,FORMAT(CP1.ProposedCompletedDate,'dd/MM/yyyy') ProposedCompletedDate
		FROM dwh.sy_V_BCVH_IMPORT_CAPEX1 cp
			INNER JOIN [dbo].[udtf_GetManagementShoppingCenters](@UserId) S ON CP.MA_TTTM = S.No
			INNER JOIN main.CAPEX02Details CP2 ON CP.MA_TTTM = CP2.ShoppingCenterNo
			LEFT JOIN CTE2 CP1  ON CP.MA_TTTM = CP1.ShoppingCenterNo
		WHERE 
		YEAR(CP2.ImplementDate) = @Year
		AND MONTH(CP2.ImplementDate) <= @Month
		
   END
	
	
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_CAPEX01_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_CAPEX01_Upload]
	
	@ReportPeriodId uniqueidentifier,
	@UserId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;


	IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	BEGIN
	
	  SELECT Id
				,[No] AS ShoppingCenterNo
			FROM cmn.ShoppingCentres
			WHERE IsDeleted = 0;
	SELECT DisplayText AS BrowsingStatus
		FROM cmn.ConfigTexts
		WHERE ConfigGroup ='CAPEX01BrowsingStatus'
	SELECT DisplayText AS ProgressEvaluation
		FROM cmn.ConfigTexts
		WHERE ConfigGroup ='CAPEX01ProgressEvaluation'
	SELECT DisplayText AS CauseGroup
		FROM cmn.ConfigTexts 
		WHERE ConfigGroup ='CAPEX01CauseGroup'
	SELECT DisplayText AS ContinueDepartment
		FROM cmn.ConfigTexts
		WHERE ConfigGroup ='CAPEX01ContinueDepartment'

	END
	ELSE
	BEGIN
	
		SELECT 	Id
			,[No] AS ShoppingCenterNo
			FROM IERP_BI_WEBPORTAL.[dbo].[udtf_GetManagementShoppingCenters](@UserId)
			SELECT DisplayText
		FROM cmn.ConfigTexts
		WHERE ConfigGroup ='CAPEX01BrowsingStatus'
	SELECT DisplayText
		FROM cmn.ConfigTexts
		WHERE ConfigGroup ='CAPEX01ProgressEvaluation'
	SELECT DisplayText
		FROM cmn.ConfigTexts
		WHERE ConfigGroup ='CAPEX01CauseGroup'
	SELECT DisplayText
		FROM cmn.ConfigTexts
		WHERE ConfigGroup ='CAPEX01ContinueDepartment'
	END
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_CAPEX02_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_CAPEX02_Download]
	 @ReportPeriodId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;


		SELECT 
		[MA_TTTM] ShoppingCenterNo
		,[TEN_TTTM] ShoppingCenterName
		,[NHOM_NGAN_SACH] BudgetGroup
      ,[BO_PHAN] Department
      ,[NOI_DUNG_THUC_HIEN]	ImplementContent
      ,[KH_NGAN_SACH_THEO_PC]  BudgetPlan
      ,[SO_THANG_THUC_HIEN]	 NumberOfImplementMonth
      ,FORMAT([NGAY_THUC_HIEN],'dd/MM/yyyy')	 ImplementDate
      ,FORMAT([NGAY_HOAN_THANH],'dd/MM/yyyy')  CompletionDate
	  FROM [dwh].sy_V_BCVH_IMPORT_CAPEX2

	
	
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_CAPEX02_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_CAPEX02_Upload]
	
	@ReportPeriodId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;
	
	  SELECT 	Id
				,[No] AS ShoppingCenterNo
			FROM cmn.ShoppingCentres
			WHERE IsDeleted = 0
	SELECT DisplayText AS BudgetGroup
		FROM cmn.ConfigTexts
		WHERE ConfigGroup ='CAPEX02BudgetGroup'
	SELECT DisplayText AS Department
		FROM cmn.ConfigTexts
		WHERE ConfigGroup ='CAPEX02Department'
	
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_CAPEX03_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_CAPEX03_Download]
	 @ReportPeriodId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;


		SELECT 
		[MA_TTTM] ShoppingCenterNo
		,[TEN_TTTM] ShoppingCenterName
		,[NHOM_NGAN_SACH] BudgetGroup
      ,[BO_PHAN] Department
      ,[NOI_DUNG_THUC_HIEN]	ImplementContent
      ,[KH_NGAN_SACH_THEO_PC]  BudgetPlan
      ,[SO_THANG_THUC_HIEN]	 NumberOfImplementMonth
      ,FORMAT([NGAY_THUC_HIEN],'dd/MM/yyyy')	 ImplementDate
      ,FORMAT([NGAY_HOAN_THANH],'dd/MM/yyyy')  CompletionDate
	  FROM [dwh].sy_V_BCVH_IMPORT_CAPEX2

	
	
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_CAPEX03_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_CAPEX03_Upload]
	
	@ReportPeriodId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;
	
	  SELECT 	Id
				,[No] AS ShoppingCenterNo
			FROM cmn.ShoppingCentres
			WHERE IsDeleted = 0
	SELECT DisplayText AS BudgetGroup
		FROM cmn.ConfigTexts
		WHERE ConfigGroup ='CAPEX03BudgetGroup'
	SELECT DisplayText AS Department
		FROM cmn.ConfigTexts
		WHERE ConfigGroup ='CAPEX03Department'
	
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_CM01_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_CM01_Download]
@ReportPeriodId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;


		SELECT 
			[MA_TTTM] ShoppingCenterNo
			,[TEN_TTTM] ShoppingCenterName
			,THANG Month
			, SAN_LUONG_DIEN ElectricityOutput
			, DON_GIA_DIEN	ElectricityPrice
			, SAN_LUONG_NUOC  WaterOutput
			, DON_GIA_NUOC WaterPrice
			, SO_LUONG_DIEU_HOA_KHONG_KHI	COPChilerOutput
			, DON_GIA_DIEU_HOA_KHONG_KHI  COPChilerPrice
			, HE_SO_DH_KK	CoefficientOfPlan
			, SAN_LUONG_GAS	 GasOutput
			, DON_GIA_GAS	GasPrice
			, SAN_LUONG_NANG_LUONG_KHAC	 OtherEnergyOutput
			, DON_GIA_NANG_LUONG_KHAC  OtherEnergyPrice
			, DOANH_THU_CHO_THUE_THUNG_RAC	 RevenueOfLeaseForTrashBasket
			, KHOI_LUONG_RAC_NGUY_HAI_CC	HouseholdWastePublic
			, KHOI_LUONG_RAC_SINH_HOAT_CC	HazardousWastePublic
			, KHOI_LUONG_RAC_TAI_CHE_CC	 RecyclableWastePublic
			, KHOI_LUONG_RAC_NGUY_HAI_GH  HouseholdWasteStore
			, KHOI_LUONG_RAC_SINH_HOAT_GH  HazardousWasteStore
			, KHOI_LUONG_RAC_TAI_CHE_GH	 RecyclableWasteStore
			, S0_LUONG_BAY_CHUOT   MouseTrapNumber
			, DOANH_THU_TGX_THUE_BAO  TGXSubscriptionRevenue
			, DOANH_THU_TGX_VANG_LAI  TGXFrequentRevenue
			, SO_LUOT_XE_THUE_BAO_XE_MAY  TurnOfCharteredMotor
			, SO_LUOT_XE_THUE_BAO_XE_DAP TurnOfCharteredBike
			, SO_LUOT_XE_THUE_BAO_XE_O_TO  TurnOfCharteredCar
			, SO_LUOT_XE_VANG_LAI_XE_MAY  TurnOfFrequentMotor
			, SO_LUOT_XE_VANG_LAI_XE_DAP  TurnOfFrequentBike
			, SO_LUOT_XE_VANG_LAI_XE_O_TO  TurnOfFrequentCar
			, SO_SLOT_XE_THEO_QUY_HOACH_XE_MAY	  NumberOfMotorSlotAsPlan
			, SO_SLOT_XE_THEO_QUY_HOACH_XE_DAP	  NumberOfBikeSlotAsPlan
			, SO_SLOT_XE_THEO_QUY_HOACH_XE_O_TO	 NumberOfCarSlotAsPlan
			, SO_LUONG_THE_TU_XE_MAY  MotorMagneticCard
			, SO_LUONG_THE_TU_XE_DAP  BikeMagneticCard
			, SO_LUONG_THE_TU_XE_O_TO	CarMagneticCard
			, SO_LUONG_VE_GIAY_XE_MAY  MotorTicket
			, SO_LUONG_VE_GIAY_XE_DAP	BikeTicket
			, SO_LUONG_VE_GIAY_XE_O_TO	CarTicket

	  FROM [dwh].[sy_V_BCVH_IMPORT_CM1]
	  ORDER BY MA_TTTM,THANG
			
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_CM01_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_CM01_Upload]
	
	@ReportPeriodId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;
	
	  SELECT 	Id
				,[No] AS ShoppingCenterNo
			FROM cmn.ShoppingCentres 
			WHERE IsDeleted = 0
	
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_CN01_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_CN01_Download]
	@ReportPeriodId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;

	IF EXISTS (SELECT 1 FROM (
		SELECT 
			  [MA_TTTM] ShoppingCenterNo
			  ,[TEN_TTTM] ShoppingCenterName
			  ,MA_CHUOI ChainNo
			  ,MA_KH  CustomerNo
			  ,TEN_KH  CustomerName
			  ,[MA_HD] ContractNo
			  ,[VI_TRI] Location
			  ,[TEN_GIAN_HANG] StoreName
			  ,TRANG_THAI_HD   ContractStatus
			  ,CONG_NO_PHAI_THU	AccountReceivable
			  ,TRONG_HAN  DueDateAmount
			  ,QUA_HAN_DUOI_30_NGAY	 OverDueAmount30D
			  ,QUA_HAN_30_90_NGAY  OverDueAmount31To90D
			  ,QUA_HAN_91_365_NGAY	OverDueAmount91To365D
			  ,QUA_HAN_TREN_365_NGAY OverDueAmount365D
			  ,NHAN_SU_PHU_TRACH  StaffManager
			  ,PHAN_NHOM_CHI_TIEU  TargetGrouping
			  ,LOAI_HD ContractType
			  ,MUC_TIEU_NO_CU  OldTargetDebt
			  ,MUC_TIEU_NO_MOI NewTargetDebt
		  FROM [dwh].sy_V_BCVH_IMPORT_CN1
		  WHERE 
			NAM = @Year
			AND THANG = @Month
	) A)
	BEGIN
		SELECT 
			  [MA_TTTM] ShoppingCenterNo
			  ,[TEN_TTTM] ShoppingCenterName
			  ,MA_CHUOI ChainNo
			  ,MA_KH  CustomerNo
			  ,TEN_KH  CustomerName
			  ,[MA_HD] ContractNo
			  ,[VI_TRI] Location
			  ,[TEN_GIAN_HANG] StoreName
			  ,TRANG_THAI_HD   ContractStatus
			  ,CONG_NO_PHAI_THU	AccountReceivable
			  ,TRONG_HAN  DueDateAmount
			  ,QUA_HAN_DUOI_30_NGAY	 OverDueAmount30D
			  ,QUA_HAN_30_90_NGAY  OverDueAmount31To90D
			  ,QUA_HAN_91_365_NGAY	OverDueAmount91To365D
			  ,QUA_HAN_TREN_365_NGAY OverDueAmount365D
			  ,NHAN_SU_PHU_TRACH  StaffManager
			  ,PHAN_NHOM_CHI_TIEU  TargetGrouping
			  ,LOAI_HD ContractType
			  ,MUC_TIEU_NO_CU  OldTargetDebt
			  ,MUC_TIEU_NO_MOI NewTargetDebt

		  FROM [dwh].sy_V_BCVH_IMPORT_CN1
		  WHERE 
			NAM = @Year
			AND THANG = @Month
		  ORDER BY [MA_TTTM];
	END
	ELSE
	BEGIN
		SELECT 
			  [MA_TTTM] ShoppingCenterNo
			  ,[TEN_TTTM] ShoppingCenterName
			  ,MA_CHUOI ChainNo
			  ,MA_KH  CustomerNo
			  ,TEN_KH  CustomerName
			  ,[MA_HD] ContractNo
			  ,[VI_TRI] Location
			  ,[TEN_GIAN_HANG] StoreName
			  ,TRANG_THAI_HD   ContractStatus
			  ,CONG_NO_PHAI_THU	AccountReceivable
			  ,TRONG_HAN  DueDateAmount
			  ,QUA_HAN_DUOI_30_NGAY	 OverDueAmount30D
			  ,QUA_HAN_30_90_NGAY  OverDueAmount31To90D
			  ,QUA_HAN_91_365_NGAY	OverDueAmount91To365D
			  ,QUA_HAN_TREN_365_NGAY OverDueAmount365D
			  ,NHAN_SU_PHU_TRACH  StaffManager
			  ,PHAN_NHOM_CHI_TIEU  TargetGrouping
			  ,LOAI_HD ContractType
			  ,MUC_TIEU_NO_CU  OldTargetDebt
			  ,MUC_TIEU_NO_MOI NewTargetDebt

		  FROM [dwh].sy_V_BCVH_IMPORT_CN1
		  WHERE 
			NAM = @Year
			AND THANG = @Month - 1
		  ORDER BY [MA_TTTM]
	END
	
	
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_CN01_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_CN01_Upload]
	@ReportPeriodId uniqueidentifier 
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;
	DROP TABLE IF EXISTS #dim_profit
	SELECT	NEWID() Id 
			,SHORT_CODE	AS ShoppingCenterNo
			,NAME	AS ShoppingCenterName
		INTO #dim_profit
		FROM dwh.sy_Dim_ProfitCenters
		WHERE SHORT_CODE LIKE '422%'
	DROP TABLE IF EXISTS #shopping_center
	SELECT 	Id
			,[No] AS ShoppingCenterNo	
			,Name AS ShoppingCenterName
		INTO  #shopping_center
		FROM cmn.ShoppingCentres   sc
		WHERE IsDeleted = 0
	UPDATE #dim_profit
	SET #dim_profit.Id =  #shopping_center.Id
	FROM  #shopping_center
	WHERE #dim_profit.ShoppingCenterName =#shopping_center.ShoppingCenterName

	SELECT Id
			,ShoppingCenterNo
			,ShoppingCenterName
	FROM #shopping_center  
	UNION ALL
	SELECT Id
			,ShoppingCenterNo
			,ShoppingCenterName
	FROM #dim_profit 

			
	SELECT DisplayText AS TargetGrouping
	FROM cmn.ConfigTexts
	WHERE ConfigGroup ='CN01TargetGrouping';
	SELECT DisplayText AS ContractType
	FROM cmn.ConfigTexts
	WHERE ConfigGroup = 'CN01ContractType';
	--SELECT ContractNo00
	--	FROM [dwh].[sy_V_SAPS4_ZTB_RE31A2]
	
END
GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_CN02_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template CN02
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_CN02_Download]
		@ReportPeriodId uniqueidentifier,
		@UserId uniqueidentifier

AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;
	IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	BEGIN
		SELECT 
			 [MA_TTTM]	  ShoppingCenterNo
			,[TEN_TTTM] ShoppingCenterName
			,[NHAN_SU_PHU_TRACH] StaffManager
			,[MA_CHUOI]	ChainNo
			,[MA_KH] CustomerNo
			,[TEN_KH] CustomerName
			,[MA_HD]  ContractNo
			,[VI_TRI] Location
			,[TEN_GIAN_HANG] StoreName
			,[TRANG_THAI_HD]  ContractStatus
			,MUC_TIEU_NO_CU OldTargetDebt
			,MUC_TIEU_NO_MOI NewTargetDebt
			,LOAI_HOP_DONG ContractType
			,0 AS D01
			,0 AS D02
			,0 AS D03
			,0 AS D04
			,0 AS D05
			,0 AS D06
			,0 AS D07
			,0 AS D08
			,0 AS D09
			,0 AS D10
			,0 AS D11
			,0 AS D12
			,0 AS D13
			,0 AS D14
			,0 AS D15
			,0 AS D16
			,0 AS D17
			,0 AS D18
			,0 AS D19
			,0 AS D20
			,0 AS D21
			,0 AS D22
			,0 AS D23
			,0 AS D24
			,0 AS D25
			,0 AS D26
			,0 AS D27
			,0 AS D28
			,0 AS D29
			,0 AS D30
			,0 AS D31
		  FROM [dwh].sy_V_BCVH_IMPORT_CN2
		  WHERE 
			NAM = @Year
			AND THANG = @Month;
	END
	ELSE
	BEGIN 	
		WITH CTE_SC AS ( 
			SELECT	[MA_TTTM] AS ShoppingCenterNo
					,[TEN_TTTM] ShoppingCenterName
					,[NHAN_SU_PHU_TRACH] StaffManager
					,[MA_CHUOI]	ChainNo
					,[MA_KH] CustomerNo
					,[TEN_KH] CustomerName
					,[MA_HD]  ContractNo
					,[VI_TRI] Location
					,[TEN_GIAN_HANG] StoreName
					,[TRANG_THAI_HD]  ContractStatus
					,MUC_TIEU_NO_CU OldTargetDebt
					,MUC_TIEU_NO_MOI NewTargetDebt
					,LOAI_HOP_DONG ContractType
				  FROM [dwh].sy_V_BCVH_IMPORT_CN2 cn2
					INNER JOIN [udtf_GetManagementShoppingCenters](@UserId) U ON cn2.MA_TTTM = U.No
				  WHERE NAM = @Year
						AND THANG = @Month
		)
		,CTE_DIM AS (
			SELECT	[MA_TTTM] AS ShoppingCenterNo
					,[TEN_TTTM] ShoppingCenterName
					,[NHAN_SU_PHU_TRACH] StaffManager
					,[MA_CHUOI]	ChainNo
					,[MA_KH] CustomerNo
					,[TEN_KH] CustomerName
					,[MA_HD]  ContractNo
					,[VI_TRI] Location
					,[TEN_GIAN_HANG] StoreName
					,[TRANG_THAI_HD]  ContractStatus
					,MUC_TIEU_NO_CU OldTargetDebt
					,MUC_TIEU_NO_MOI NewTargetDebt
					,LOAI_HOP_DONG ContractType
				  FROM [dwh].sy_V_BCVH_IMPORT_CN2 cn2
				  WHERE NAM = @Year
						AND THANG = @Month
						AND MA_TTTM LIKE '422%'
		)
		,CTE_JOIN AS (
			SELECT CTE_DIM.* 
				FROM CTE_DIM 
					INNER JOIN CTE_SC ON CTE_DIM.ShoppingCenterName = CTE_SC.ShoppingCenterName
		)
		SELECT	ShoppingCenterNo
				, ShoppingCenterName
				, StaffManager
				,	ChainNo
				, CustomerNo
				, CustomerName
				,  ContractNo
				, Location
				, StoreName
				,  ContractStatus
				, OldTargetDebt
				, NewTargetDebt
				, ContractType
				,0 AS D01
				,0 AS D02
				,0 AS D03
				,0 AS D04
				,0 AS D05
				,0 AS D06
				,0 AS D07
				,0 AS D08
				,0 AS D09
				,0 AS D10
				,0 AS D11
				,0 AS D12
				,0 AS D13
				,0 AS D14
				,0 AS D15
				,0 AS D16
				,0 AS D17
				,0 AS D18
				,0 AS D19
				,0 AS D20
				,0 AS D21
				,0 AS D22
				,0 AS D23
				,0 AS D24
				,0 AS D25
				,0 AS D26
				,0 AS D27
				,0 AS D28
				,0 AS D29
				,0 AS D30
				,0 AS D31
			FROM CTE_SC
		UNION ALL
		SELECT	ShoppingCenterNo
				, ShoppingCenterName
				, StaffManager
				,	ChainNo
				, CustomerNo
				, CustomerName
				,  ContractNo
				, Location
				, StoreName
				,  ContractStatus
				, OldTargetDebt
				, NewTargetDebt
				, ContractType
				,0 AS D01
				,0 AS D02
				,0 AS D03
				,0 AS D04
				,0 AS D05
				,0 AS D06
				,0 AS D07
				,0 AS D08
				,0 AS D09
				,0 AS D10
				,0 AS D11
				,0 AS D12
				,0 AS D13
				,0 AS D14
				,0 AS D15
				,0 AS D16
				,0 AS D17
				,0 AS D18
				,0 AS D19
				,0 AS D20
				,0 AS D21
				,0 AS D22
				,0 AS D23
				,0 AS D24
				,0 AS D25
				,0 AS D26
				,0 AS D27
				,0 AS D28
				,0 AS D29
				,0 AS D30
				,0 AS D31
			FROM CTE_JOIN
			

	END
END


GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_CN02_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_CN02_Upload]
	@ReportPeriodId uniqueidentifier, 
	@UserId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;
	

 
	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;

	IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	BEGIN
		SELECT	Id
				,No ShoppingCenterNo
			FROM cmn.ShoppingCentres


		SELECT Name ShoppingCenterName
			FROM cmn.ShoppingCentres	
			WHERE Name IS NOT NULL	 
		SELECT	Id
			,No ShoppingCenterNoHide
		FROM cmn.ShoppingCentres	
		

	END
	ELSE
	BEGIN
		SELECT	Id
				,No ShoppingCenterNo
			FROM  VCR_BI_WEBPORTAL.[dbo].[udtf_GetManagementShoppingCenters](@UserId)	
			

		SELECT Name ShoppingCenterName
			FROM VCR_BI_WEBPORTAL.[dbo].[udtf_GetManagementShoppingCenters](@UserId)	
			WHERE Name IS NOT NULL
		SELECT	Id
				,No ShoppingCenterNoHide
			FROM  VCR_BI_WEBPORTAL.[dbo].[udtf_GetManagementShoppingCenters](@UserId)	
		

	END
END
GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_CN03_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template CN03
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_CN03_Download]
	@ReportPeriodId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;
		SELECT 
			[MA_TTTM] ShoppingCenterNo
			,[TEN_TTTM] ShoppingCenterName
			,[NHAN_SU_PHU_TRACH] StaffManager
			,[MA_CHUOI]	ChainNo
			,[MA_KH] CustomerNo
			,[TEN_KH] CustomerName
			,[MA_HD]  ContractNo
			,[VI_TRI] Location
			,[TEN_GIAN_HANG] StoreName
			,[TRANG_THAI_HD]  ContractStatus
			,MUC_TIEU_NO_CU OldTargetDebt
			,MUC_TIEU_NO_MOI NewTargetDebt
			,LOAI_HOP_DONG ContractType
			,0 AS D01
			,0 AS D02
			,0 AS D03
			,0 AS D04
			,0 AS D05
			,0 AS D06
			,0 AS D07
			,0 AS D08
			,0 AS D09
			,0 AS D10
			,0 AS D11
			,0 AS D12
			,0 AS D13
			,0 AS D14
			,0 AS D15
			,0 AS D16
			,0 AS D17
			,0 AS D18
			,0 AS D19
			,0 AS D20
			,0 AS D21
			,0 AS D22
			,0 AS D23
			,0 AS D24
			,0 AS D25
			,0 AS D26
			,0 AS D27
			,0 AS D28
			,0 AS D29
			,0 AS D30
			,0 AS D31
	  FROM [dwh].sy_V_BCVH_IMPORT_CN3
	  WHERE 
		NAM = @Year
		AND THANG = @Month;

END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_CN03_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_CN03_Upload]
	@ReportPeriodId uniqueidentifier
	--,@UserId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;

	--IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	--BEGIN
	DROP TABLE IF EXISTS #dim_profit
	SELECT	NEWID() Id 
			,SHORT_CODE	AS ShoppingCenterNo
			,NAME	AS ShoppingCenterName
		INTO #dim_profit
		FROM dwh.sy_Dim_ProfitCenters
		WHERE SHORT_CODE LIKE '422%'
	DROP TABLE IF EXISTS #shopping_center
	SELECT 	Id
			,[No] AS ShoppingCenterNo	
			,Name AS ShoppingCenterName
		INTO  #shopping_center
		FROM cmn.ShoppingCentres   sc
		WHERE IsDeleted = 0
	UPDATE #dim_profit
	SET #dim_profit.Id =  #shopping_center.Id
		FROM  #shopping_center
		WHERE #dim_profit.ShoppingCenterName =#shopping_center.ShoppingCenterName

	SELECT Id
			,ShoppingCenterNo
		FROM #shopping_center  
	UNION ALL
	SELECT Id
			,ShoppingCenterNo
		FROM #dim_profit 

	SELECT ShoppingCenterName
		FROM #shopping_center  
	UNION ALL
	SELECT ShoppingCenterName
		FROM #dim_profit 
END
GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_CN04_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_CN04_Download]
	@ReportPeriodId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;

		SELECT 
			[MA_TTTM] ShoppingCenterNo
			,[TEN_TTTM] ShoppingCenterName
			,[NHAN_SU_PHU_TRACH] StaffManager
			,[MA_CHUOI]	ChainNo
			,[MA_KH] CustomerNo
			,[TEN_KH] CustomerName
			,[MA_HD]  ContractNo
			,[VI_TRI] [Location]
			,[TEN_GIAN_HANG] StoreName
			,[TRANG_THAI_HD]  ContractStatus
			,MUC_TIEU_NO_CU [OldTargetDebt]
			,MUC_TIEU_NO_MOI [NewTargetDebt]
			,LOAI_HOP_DONG [ContractType]
			,TONG_THANG SumOfMonth
	  FROM [dwh].sy_V_BCVH_IMPORT_CN4
	  WHERE 
		NAM = @Year
		AND THANG = @Month;
	
	
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_HK01_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_HK01_Download]
	@UserId uniqueidentifier
	,@ReportPeriodId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;
	 IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	BEGIN
		SELECT 
		  HK1.[MA_TTTM] ShoppingCenterNo
		  ,HK1.[TEN_TTTM] ShoppingCenterName
		  ,HK1.[DOANH_THU_CHO_THUE_THUNG_RAC] RevenueOfLeaseForTrashBasket
		  ,HK1.[KHOI_LUONG_RAC_SINH_HOAT_CC] HouseholdWasteKg
		  ,HK1.[KHOI_LUONG_RAC_NGUY_HAI_CC] HazardousWasteKg
		  ,HK1.[DOANH_THU_RAC_NGUY_HAI_CC] HazardousWasteRevenue
		  ,HK1.[KHOI_LUONG_RAC_TAI_CHE_CC] RecycledWasteKg
		  ,HK1.[DOANH_THU_RAC_TAI_CHE_CC] RecyclableRevenue
		  ,HK1.[KHOI_LUONG_TUI_NILON] PlasticBagKg
		  ,HK1.[S0_LUONG_BAY_CHUOT] MouseTraps
		  ,HK1.[DIEN_TICH_PHUN_DIET_CON_TRUNG] InsecticideAreaMeter  
	  FROM [dwh].[sy_V_BCVH_IMPORT_HK1] HK1
	 END
	ELSE
	BEGIN
	SELECT 
		  HK1.[MA_TTTM] ShoppingCenterNo
		  ,HK1.[TEN_TTTM] ShoppingCenterName
		  ,HK1.[DOANH_THU_CHO_THUE_THUNG_RAC] RevenueOfLeaseForTrashBasket
		  ,HK1.[KHOI_LUONG_RAC_SINH_HOAT_CC] HouseholdWasteKg
		  ,HK1.[KHOI_LUONG_RAC_NGUY_HAI_CC] HazardousWasteKg
		  ,HK1.[DOANH_THU_RAC_NGUY_HAI_CC] HazardousWasteRevenue
		  ,HK1.[KHOI_LUONG_RAC_TAI_CHE_CC] RecycledWasteKg
		  ,HK1.[DOANH_THU_RAC_TAI_CHE_CC] RecyclableRevenue
		  ,HK1.[KHOI_LUONG_TUI_NILON] PlasticBagKg
		  ,HK1.[S0_LUONG_BAY_CHUOT] MouseTraps
		  ,HK1.[DIEN_TICH_PHUN_DIET_CON_TRUNG] InsecticideAreaMeter  
	  FROM [dwh].[sy_V_BCVH_IMPORT_HK1]	 HK1
	  INNER JOIN [dbo].[udtf_GetManagementShoppingCenters](@UserId) S ON HK1.MA_TTTM = S.No
	 END
	
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_HK01_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_HK01_Upload]
	@UserId uniqueidentifier
	,@ReportPeriodId uniqueidentifier

AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;

	IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	BEGIN
			
		SELECT 	Id
				,[No] AS ShoppingCenterNo
			FROM cmn.ShoppingCentres 
			WHERE IsDeleted = 0
	   SELECT 	Id
				,Name as ShoppingCenterName
			FROM cmn.ShoppingCentres
			WHERE IsDeleted = 0
			
	END
	ELSE
	BEGIN
		
		SELECT 	Id
				,[No] AS ShoppingCenterNo
			FROM IERP_BI_WEBPORTAL.[dbo].[udtf_GetManagementShoppingCenters](@UserId)
		SELECT 	Id
				,Name as ShoppingCenterName
			FROM IERP_BI_WEBPORTAL.[dbo].[udtf_GetManagementShoppingCenters](@UserId)
	END
END
GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_HK02_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_HK02_Download]
	@ReportPeriodId uniqueidentifier,

	@UserId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;
	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;

	IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	BEGIN
		SELECT 
		  HK2.[MA_TTTM] ShoppingCenterNo
		  ,HK2.[TEN_TTTM] ShoppingCenterName
		  ,HK2.[MA_HD] ContractNo
		  ,HK2.[VI_TRI] Location
		  ,HK2.[TEN_GIAN_HANG] StoreName
		  ,HK2.[SO_LUONG_RAC_SINH_HOAT] HouseholdWasteOutput
		  ,HK2.[DOANH_THU_RAC_SINH_HOAT] HouseholdWasteRevenue
		  ,HK2.[SO_LUONG_RAC_NGUY_HAI] HazardousWasteOutput
		  ,HK2.[DOANH_THU_RAC_NGUY_HAI] HazardousWasteRevenue
		  ,HK2.[SO_LUONG_RAC_TAI_CHE] RecyclableWasteOutput
		  ,HK2.[DOANH_THU_RAC_TAI_CHE] RecyclableWasteRevenue
	  FROM [dwh].[sy_V_BCVH_IMPORT_HK2] HK2
	  WHERE 
		NAM = @Year
		AND THANG = @Month;
	END
	ELSE
	BEGIN
		SELECT 
		  HK2.[MA_TTTM] ShoppingCenterNo
		  ,HK2.[TEN_TTTM] ShoppingCenterName
		  ,HK2.[MA_HD] ContractNo
		  ,HK2.[VI_TRI] Location
		  ,HK2.[TEN_GIAN_HANG] StoreName
		  ,HK2.[SO_LUONG_RAC_SINH_HOAT] HouseholdWasteOutput
		  ,HK2.[DOANH_THU_RAC_SINH_HOAT] HouseholdWasteRevenue
		  ,HK2.[SO_LUONG_RAC_NGUY_HAI] HazardousWasteOutput
		  ,HK2.[DOANH_THU_RAC_NGUY_HAI] HazardousWasteRevenue
		  ,HK2.[SO_LUONG_RAC_TAI_CHE] RecyclableWasteOutput
		  ,HK2.[DOANH_THU_RAC_TAI_CHE] RecyclableWasteRevenue
	  FROM [dwh].[sy_V_BCVH_IMPORT_HK2] HK2
		INNER JOIN [dbo].[udtf_GetManagementShoppingCenters](@UserId) S ON HK2.MA_TTTM = S.No	 
	  WHERE 
		NAM = @Year
		AND THANG = @Month;
	END

	
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_HK02_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_HK02_Upload]
	@ReportPeriodId uniqueidentifier,
	@UserId uniqueidentifier
	

AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;

	IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	BEGIN
			
		SELECT 	Id
				,[No] AS ShoppingCenterNo
			FROM cmn.ShoppingCentres 
			WHERE IsDeleted = 0

				
		SELECT 	Id
				,Name AS ShoppingCenterName
			FROM cmn.ShoppingCentres 
			WHERE IsDeleted = 0
		SELECT DISTINCT Location
			FROM [dwh].[sy_Dim_Rentroll]
			
	END
	ELSE
	BEGIN
		
		SELECT 	Id
				,[No] AS ShoppingCenterNo
			FROM IERP_BI_WEBPORTAL.[dbo].[udtf_GetManagementShoppingCenters](@UserId)

		SELECT 	Id
				,Name AS ShoppingCenterName
			FROM IERP_BI_WEBPORTAL.[dbo].[udtf_GetManagementShoppingCenters](@UserId)
		SELECT DISTINCT Location
			FROM [dwh].[sy_Dim_Rentroll]
	END
END
GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_HTGH01_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_HTGH01_Download]
	@ReportPeriodId uniqueidentifier
	,@UserId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;

	IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	BEGIN
		--WITH cte1 AS (
		--	SELECT TOP 1 HTGHT.*, Month 
		--	FROM main.HTGH1Details HTGHT
		--		INNER JOIN main.TemplateUploads TU ON HTGHT.TemplateUploadId = TU.Id
		--		INNER JOIN cmn.ReportPeriods R ON TU.ReportPeriodId = R.Id

		--	WHERE Na = @Year AND Month <= @Month
		--	ORDER BY Month DESC
		--)
		--,CTE2 AS (
		--	SELECT HTGHT.*, R.Month FROM main.HTGH1Details  HTGHT
		--		INNER JOIN main.TemplateUploads TU ON HTGHT.TemplateUploadId = TU.Id
		--		INNER JOIN cmn.ReportPeriods R ON TU.ReportPeriodId = R.Id
		--		INNER JOIN cte1 ON R.Month = cte1.Month
			  
		--)
		SELECT DISTINCT 
			HTGH.MA_TTTM ShoppingCenterNo
			,HTGH.TEN_TTTM ShoppingCenterName
			,HTGH.MA_HD ContractNo
			,HTGH.VI_TRI Location
			,HTGH.TEN_GIAN_HANG Store
			,HTGH.TEN_CHUOI StoreChain
			,FORMAT(HTGH.NGAY_KET_THUC_HD_TREN_SAP,'dd/MM/yyyy') CompletionDateSAP
			,HTGH.TINH_TRANG_HOAN_THIEN_HO_SO CompletionStatus
			,FORMAT(HTGH.NGAY_BAT_DAU,'dd/MM/yyyy') StartDate
			,FORMAT(HTGH.NGAY_KET_THUC,'dd/MM/yyyy') EndDate
			,HTGH.SO_TIEN_HO_TRO_BANG_TIEN_THUE RentalPriceDiscount
			,HTGH.SO_TIEN_HO_TRO_BANG_VOURCHER ServiceFeeDiscount
		FROM dwh.sy_V_BCVH_IMPORT_HTGH1 HTGH 	
			
		WHERE NAM  = @Year
			AND THANG = @Month 
		
	END
	ELSE
	BEGIN
		--	WITH cte1 AS (
		--	SELECT TOP 1 HTGHT.*, Month 
		--	FROM main.HTGH1Details HTGHT
		--		INNER JOIN main.TemplateUploads TU ON HTGHT.TemplateUploadId = TU.Id
		--		INNER JOIN cmn.ReportPeriods R ON TU.ReportPeriodId = R.Id

		--	WHERE Year = @Year AND Month <= @Month
		--	ORDER BY Month DESC
		--)
		--,CTE2 AS (
		--	SELECT HTGHT.*, R.Month FROM main.HTGH1Details  HTGHT
		--		INNER JOIN main.TemplateUploads TU ON HTGHT.TemplateUploadId = TU.Id
		--		INNER JOIN cmn.ReportPeriods R ON TU.ReportPeriodId = R.Id
		--		INNER JOIN cte1 ON R.Month = cte1.Month
			  
		--)
		SELECT DISTINCT 
			HTGH.MA_TTTM ShoppingCenterNo
			,HTGH.TEN_TTTM ShoppingCenterName
			,HTGH.MA_HD ContractNo
			,HTGH.VI_TRI Location
			,HTGH.TEN_GIAN_HANG Store
			,HTGH.TEN_CHUOI StoreChain
			,FORMAT(HTGH.NGAY_KET_THUC_HD_TREN_SAP,'dd/MM/yyyy') CompletionDateSAP
			,HTGH.TINH_TRANG_HOAN_THIEN_HO_SO CompletionStatus
			,FORMAT(HTGH.NGAY_BAT_DAU,'dd/MM/yyyy') StartDate
			,FORMAT(HTGH.NGAY_KET_THUC,'dd/MM/yyyy') EndDate
			,HTGH.SO_TIEN_HO_TRO_BANG_TIEN_THUE RentalPriceDiscount
			,HTGH.SO_TIEN_HO_TRO_BANG_VOURCHER ServiceFeeDiscount
		FROM dwh.sy_V_BCVH_IMPORT_HTGH1 HTGH 	
			INNER JOIN [dbo].[udtf_GetManagementShoppingCenters](@UserId) S ON HTGH.MA_TTTM = S.No	 
		
		WHERE NAM  = @Year
			AND THANG = @Month 
	END

	
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_HTGH01_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_HTGH01_Upload]
	@ReportPeriodId uniqueidentifier, 
	@UserId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;

	IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	BEGIN
			
		SELECT 	Id
				,[No] AS ShoppingCenterNo
			FROM cmn.ShoppingCentres 
			WHERE IsDeleted = 0
		SELECT DISTINCT Location
			FROM [dwh].[sy_Dim_Rentroll]
		SELECT DisplayText AS CompletionStatus
			FROM cmn.ConfigTexts
			WHERE ConfigGroup ='HTGH01CompletionStatus'
	END
	ELSE
	BEGIN
		
		SELECT 	Id
				,[No] AS ShoppingCenterNo
			FROM IERP_BI_WEBPORTAL.[dbo].[udtf_GetManagementShoppingCenters](@UserId)
		SELECT DISTINCT Location
			FROM [dwh].[sy_Dim_Rentroll]
		SELECT DisplayText AS CompletionStatus
			FROM cmn.ConfigTexts
			WHERE ConfigGroup ='HTGH01CompletionStatus'
	END
END
GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_HTGH02_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_HTGH02_Download]
	@ReportPeriodId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;

	SELECT 
		@Year = Year
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;
	SELECT DISTINCT
		  HTGH2.[MA_TTTM] ShoppingCenterNo
		  ,HTGH2.TEN_TTTM ShoppingCenterName
		  ,HTGH2.[MA_HD] ContractNo
		  ,HTGH2.[VI_TRI] Location
		  ,HTGH2.[TEN_GIAN_HANG] Store
		  ,HTGH2.[TEN_CHUOI] StoreChain
		  ,FORMAT(HTGH2.NGAY_KET_THUC_HD_TREN_SAP,'dd/MM/yyyy') CompletionDateSAP
		  ,HTGH2.NGUOI_PHU_TRACH Curator  
		  ,HTGH2.TONG_DOANH_THU TotalRevenueOfYear
		  ,HTGH2.TY_LE_HO_TRO DiscountPercent
		  ,HTGH2.NGAY_BAT_DAU StartDate
		  ,HTGH2.NGAY_KET_THUC EndDate
		  ,HTGH2.SO_TIEN_HO_TRO_BANG_TIEN_THUE_KE_HOACH RentalPriceDiscount
		  ,HTGH2.SO_TIEN_HO_TRO_BANG_VOURCHER_KE_HOACH VoucherPrice
	  FROM [dwh].sy_V_BCVH_IMPORT_HTGH2 HTGH2
	  WHERE 
		NAM = @Year
	  ORDER BY MA_TTTM,VI_TRI
	
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_HTGH02_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_HTGH02_Upload]
	@ReportPeriodId uniqueidentifier 
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;

		
		SELECT 	Id
				,[No] AS ShoppingCenterNo
			FROM cmn.ShoppingCentres 
			WHERE IsDeleted = 0
		SELECT DISTINCT Location
			FROM [dwh].[sy_Dim_Rentroll]
	
END
GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_HTGH03_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_HTGH03_Download]
	@ReportPeriodId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;

	BEGIN
		SELECT 
		  [MA_TTTM] ShoppingCenterNo
		  ,TEN_TTTM ShoppingCenterName
		  ,[MA_HD] ContractNo
		  ,[VI_TRI] Location
		  ,[TEN_GIAN_HANG] Store
		  ,FORMAT( NGAY_KET_THUC_HD_TREN_SAP,'dd/MM/yyyy') CompletionDateSAP
		  ,SO_TIEN_LUY_KE_HO_TRO_TUNG_GH_TIEN_THUE   CumulativeOfDiscountPrice
		  ,SO_TIEN_LUY_KE_HO_TRO_GH_VOURCHER CumulativeOfDiscountPrice
	
	  FROM [dwh].sy_V_BCVH_IMPORT_HTGH3 HTGH1
	  WHERE 
		NAM = @Year
		AND THANG = @Month;
	END
	
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_KT01_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_KT01_Download]
	@ReportPeriodId uniqueidentifier,
	@UserId uniqueidentifier
AS
BEGIN
	DECLARE @Year INT;
	DECLARE @Month INT;
	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;
	IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	BEGIN
		SELECT 
		  KT1.[MA_TTTM] ShoppingCenterNo
		  ,KT1.[TEN_TTTM] ShoppingCenterName
		  ,KT1.[MA_HD] ContractNo
		  ,KT1.[VI_TRI] Location
		  ,KT1.[TEN_GIAN_HANG] StoreName
		  ,KT1.[SAN_LUONG_DIEN] ElectricityOutput
		  ,KT1.[DON_GIA_DIEN] ElectricityPrice
		  ,KT1.[SAN_LUONG_NUOC] WaterOutput
		  ,KT1.[DON_GIA_NUOC] WaterPrice
		  ,KT1.[SAN_LUONG_COP_CHILER] COPChilerOutput
		  ,KT1.[HE_SO_COP_CHILER] CoefficientOfPlan
		  ,KT1.[DON_GIA_COP_CHILER] COPChilerPrice
		  ,KT1.[SAN_LUONG_GAS] GasOutput
		  ,KT1.[DON_GIA_GAS] GasPrice
		  ,KT1.[SAN_LUONG_NANG_LUONG_KHAC] OtherEnergyOutput
		  ,KT1.[DON_GIA_NANG_LUONG_KHAC] OtherEnergyPrice
	  FROM [dwh].[sy_V_BCVH_IMPORT_KT1] KT1
	  WHERE 
		NAM = @Year
		AND THANG = @Month;
	END
	ELSE
	BEGIN
		SELECT 
		  KT1.[MA_TTTM] ShoppingCenterNo
		  ,KT1.[TEN_TTTM] ShoppingCenterName
		  ,KT1.[MA_HD] ContractNo
		  ,KT1.[VI_TRI] Location
		  ,KT1.[TEN_GIAN_HANG] StoreName
		  ,KT1.[SAN_LUONG_DIEN] ElectricityOutput
		  ,KT1.[DON_GIA_DIEN] ElectricityPrice
		  ,KT1.[SAN_LUONG_NUOC] WaterOutput
		  ,KT1.[DON_GIA_NUOC] WaterPrice
		  ,KT1.[SAN_LUONG_COP_CHILER] COPChilerOutput
		  ,KT1.[HE_SO_COP_CHILER] CoefficientOfPlan
		  ,KT1.[DON_GIA_COP_CHILER] COPChilerPrice
		  ,KT1.[SAN_LUONG_GAS] GasOutput
		  ,KT1.[DON_GIA_GAS] GasPrice
		  ,KT1.[SAN_LUONG_NANG_LUONG_KHAC] OtherEnergyOutput
		  ,KT1.[DON_GIA_NANG_LUONG_KHAC] OtherEnergyPrice
	  FROM [dwh].[sy_V_BCVH_IMPORT_KT1] KT1
		INNER JOIN [dbo].[udtf_GetManagementShoppingCenters](@UserId) S ON KT1.MA_TTTM = S.No	
		WHERE 
		NAM = @Year
		AND THANG = @Month;
	END	
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_KT01_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_KT01_Upload]
	@ReportPeriodId uniqueidentifier,
	@UserId uniqueidentifier
	

AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;

	IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	BEGIN
			
		SELECT 	Id
				,[No] AS ShoppingCenterNo
			FROM cmn.ShoppingCentres 
			WHERE IsDeleted = 0
		SELECT DISTINCT Location
			FROM [dwh].[sy_Dim_Rentroll]
			
	END
	ELSE
	BEGIN
		
		SELECT 	Id
				,[No] AS ShoppingCenterNo
			FROM VCR_BI_WEBPORTAL.[dbo].[udtf_GetManagementShoppingCenters](@UserId)
		SELECT DISTINCT Location
			FROM [dwh].[sy_Dim_Rentroll]
	END
END
GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_TK01_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_TK01_Download]
	@ReportPeriodId uniqueidentifier,
	@UserId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;
	IF OBJECT_ID(N'tempdb..#T') IS NOT NULL
		DROP TABLE #T
	IF OBJECT_ID(N'tempdb..#T1') IS NOT NULL
			DROP TABLE #T1
	IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	BEGIN
		WITH cte1 AS (
			SELECT  TOP 1 Month 
			FROM main.TK1Details TK
				INNER JOIN main.TemplateUploads TU ON TK.TemplateUploadId = TU.Id
				INNER JOIN cmn.ReportPeriods R ON TU.ReportPeriodId = R.Id

			WHERE Year = @Year AND Month <=@Month
					AND TU.Status IN (N'InEffect', N'Confirmed')
			ORDER BY Month DESC
		)
		,CTE2 AS (
			SELECT DISTINCT tk.ShoppingCenterNo,
					ShoppingCenterName, 
					R.Month,
					LocationTK1,
					Store,
					StoreChain,
					AcreageOfRentroll,
					CompletionDate,
					ContractNoTK1,
					ContractStatus
					,LeasedAcreage
					,RentalPrice
					,ServiceFee
					,LeaseStartDate
					,LeaseEndDate
				FROM main.TK1Details  TK
				INNER JOIN main.TemplateUploads TU ON TK.TemplateUploadId = TU.Id
				INNER JOIN cmn.ReportPeriods R ON TU.ReportPeriodId = R.Id
				INNER JOIN cte1 ON R.Month = cte1.Month 
		)
		SELECT DISTINCT
				Year
				,CONVERT(INT,REPLACE(TK2.MonthOfTarget,N'Tháng','')) Month
				,TK2.ShoppingCenterNo
				,TK2.ShoppingCenterName
				,TK2.ContractNo
				,TK2.Location 
				,TK2.Store
				,TK2.StoreChain
				,TK2.AcreageOfRentroll
				,FORMAT(TK1.CompletionDate,'dd/MM/yyyy') CompletionDate
				,TK1.ContractStatus
				,TK1.LeasedAcreage
				,TK1.RentalPrice
				,TK1.ServiceFee
				,FORMAT(TK1.LeaseStartDate,'dd/MM/yyyy') LeaseStartDate
				,FORMAT(TK1.LeaseEndDate,'dd/MM/yyyy') LeaseEndDate
			INTO #T
			FROM   main.TK2Details TK2 
				INNER JOIN main.TemplateUploads TU ON TK2.TemplateUploadId = TU.Id
				INNER JOIN cmn.ReportPeriods RP ON TU.ReportPeriodId = RP.Id 
				LEFT JOIN CTE2 TK1 ON TK2.ShoppingCenterNo = TK1.ShoppingCenterNo 
					AND TK2.Location = TK1.LocationTK1
					AND TK2.Store = TK1.Store AND TK2.StoreChain = TK1.StoreChain 
					AND TK2.AcreageOfRentroll = TK1.AcreageOfRentroll
			WHERE 
				RP.Year = @Year 
				AND CONVERT(INT,REPLACE(TK2.MonthOfTarget,N'Tháng','')) <=@Month		
				AND  TU.Status IN (N'InEffect', N'Confirmed') 

		-- ========================================
		-- NẾU TỒN TẠI BẢN GHI THÌ SELECT 
		-- ========================================
		IF EXISTS (SELECT 1 FROM #T)
		BEGIN 
			SELECT ShoppingCenterNo
				,ShoppingCenterName
				,ContractNo as ContractNoTK1
				,Location as LocationTK1
				,Store
				,StoreChain
				,AcreageOfRentroll
				,CompletionDate
				,ContractStatus
				,LeasedAcreage
				,RentalPrice
				,ServiceFee
				,LeaseStartDate
				,LeaseEndDate
			FROM #T
		END
		-- ========================================
		-- NẾU KHÔNG TỒN TẠI BẢN GHI THÌ SELECT  TRUNG TÂM THƯƠNG MẠI
		-- ========================================
		ELSE
		BEGIN
			SELECT DISTINCT  No ShoppingCenterNo
					, Name 	ShoppingCenterName
					,'' AS ContractNoTK1
					,'' AS LocationTK1
					,'' AS Store
					,'' AS StoreChain
					,'' AS AcreageOfRentroll
					,NULL AS  CompletionDate
					,'' AS ContractStatus
					,'' AS LeasedAcreage
					,'' AS RentalPrice
					,'' AS ServiceFee
					,NULL AS  LeaseStartDate
					,NULL AS  LeaseEndDate
			FROM cmn.ShoppingCentres
			WHERE IsDeleted = 0
		END

	END
	ELSE
	BEGIN
		WITH cte1 AS (
			SELECT TOP 1 Month 
			FROM main.TK1Details TK
				INNER JOIN main.TemplateUploads TU ON TK.TemplateUploadId = TU.Id
				INNER JOIN cmn.ReportPeriods R ON TU.ReportPeriodId = R.Id

			WHERE Year = @Year AND Month <=@Month
					AND TU.Status IN (N'InEffect', N'Confirmed')
			ORDER BY Month DESC
		)
		,CTE2 AS (
			SELECT DISTINCT tk.ShoppingCenterNo,
					ShoppingCenterName, 
					R.Month,
					LocationTK1,
					Store,
					StoreChain,
					AcreageOfRentroll,
					CompletionDate,
					ContractNoTK1,
					ContractStatus
					,LeasedAcreage
					,RentalPrice
					,ServiceFee
					,LeaseStartDate
					,LeaseEndDate
				FROM main.TK1Details  TK
				INNER JOIN main.TemplateUploads TU ON TK.TemplateUploadId = TU.Id
				INNER JOIN cmn.ReportPeriods R ON TU.ReportPeriodId = R.Id
				INNER JOIN cte1 ON R.Month = cte1.Month 
		)
		SELECT DISTINCT
				Year
				,CONVERT(INT,REPLACE(TK2.MonthOfTarget,N'Tháng','')) Month
				,TK2.ShoppingCenterNo
				,TK2.ShoppingCenterName
				,TK2.ContractNo
				,TK2.Location
				,TK2.Store
				,TK2.StoreChain
				,TK2.AcreageOfRentroll
				,FORMAT(TK1.CompletionDate,'dd/MM/yyyy') CompletionDate
				,TK1.ContractStatus
				,TK1.LeasedAcreage
				,TK1.RentalPrice
				,TK1.ServiceFee
				,FORMAT(TK1.LeaseStartDate,'dd/MM/yyyy') LeaseStartDate
				,FORMAT(TK1.LeaseEndDate,'dd/MM/yyyy') LeaseEndDate
			INTO #T1
			FROM main.TK2Details TK2 
				INNER JOIN [dbo].[udtf_GetManagementShoppingCenters](@UserId) S ON TK2.ShoppingCenterNo = S.No	
				INNER JOIN main.TemplateUploads TU ON TK2.TemplateUploadId = TU.Id
				INNER JOIN cmn.ReportPeriods RP ON TU.ReportPeriodId = RP.Id 
				LEFT JOIN CTE2 TK1 ON TK2.ShoppingCenterNo = TK1.ShoppingCenterNo 
					AND TK2.Location = TK1.LocationTK1
					AND TK2.Store = TK1.Store AND TK2.StoreChain = TK1.StoreChain 
					AND TK2.AcreageOfRentroll = TK1.AcreageOfRentroll
			WHERE 
				RP.Year = @Year 
				AND CONVERT(INT,REPLACE(TK2.MonthOfTarget,N'Tháng','')) <= @Month	 
				AND  TU.Status IN (N'InEffect', N'Confirmed')
		-- ========================================
		-- NẾU TỒN TẠI BẢN GHI THÌ SELECT 
		-- ========================================
		IF EXISTS (SELECT 1 FROM #T1)
		BEGIN 
			SELECT ShoppingCenterNo
				,ShoppingCenterName
				,ContractNo	 AS ContractNoTK1
				,Location AS LocationTK1
				,Store
				,StoreChain
				,AcreageOfRentroll
				,CompletionDate
				,ContractStatus
				,LeasedAcreage
				,RentalPrice
				,ServiceFee
				,LeaseStartDate
				,LeaseEndDate
			FROM #T1
		END
		-- ========================================
		-- NẾU KHÔNG TỒN TẠI BẢN GHI THÌ SELECT  TRUNG TÂM THƯƠNG MẠI
		-- ========================================
		ELSE
		BEGIN
			SELECT DISTINCT  No ShoppingCenterNo
				,Name 	ShoppingCenterName
				,'' AS ContractNoTK1
				,'' AS LocationTK1
				,'' AS Store
				,'' AS StoreChain
				,'' AS AcreageOfRentroll
				,NULL AS  CompletionDate
				,'' AS ContractStatus
				,'' AS LeasedAcreage
				,'' AS RentalPrice
				,'' AS ServiceFee
				,NULL AS  LeaseStartDate
				,NULL AS  LeaseEndDate
		FROM  [dbo].[udtf_GetManagementShoppingCenters](@UserId)
		END
	END
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_TK01_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[API_OperationReport_TK01_Upload]
	@ReportPeriodId uniqueidentifier,
	@UserId uniqueidentifier
	

AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;

	IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	BEGIN
			
		SELECT 	Id
				,[No] AS ShoppingCenterNo
			FROM cmn.ShoppingCentres 
			WHERE IsDeleted = 0;
	
		SELECT DISTINCT TK.ContractNo AS ContractNoTK1 
			FROM main.TK2Details TK
				INNER JOIN main.TemplateUploads TU ON TK.TemplateUploadId = TU.Id
				INNER JOIN cmn.ReportPeriods RP ON TU.ReportPeriodId = RP.Id
			WHERE TU.Status IN (N'InEffect')  AND Year = @Year
		SELECT DISTINCT TK.Location   LocationTK1
			FROM main.TK2Details TK
				INNER JOIN main.TemplateUploads TU ON TK.TemplateUploadId = TU.Id
				INNER JOIN cmn.ReportPeriods RP ON TU.ReportPeriodId = RP.Id
			WHERE  TU.Status IN (N'InEffect')  AND Year = @Year

		SELECT DisplayText AS ContractStatus
			FROM cmn.ConfigTexts
			WHERE ConfigGroup ='ContractStatus';
			
	END

	ELSE
	BEGIN
		
		SELECT 	Id
				,[No] AS ShoppingCenterNo
			FROM IERP_BI_WEBPORTAL.[dbo].[udtf_GetManagementShoppingCenters](@UserId)

		SELECT DISTINCT TK.ContractNo  ContractNoTK1
			FROM main.TK2Details TK
				INNER JOIN main.TemplateUploads TU ON TK.TemplateUploadId = TU.Id
				INNER JOIN cmn.ReportPeriods RP ON TU.ReportPeriodId = RP.Id
			WHERE TU.Status IN (N'InEffect')  AND Year = @Year
		SELECT DISTINCT TK.Location  LocationTK1
			FROM main.TK2Details TK
				INNER JOIN main.TemplateUploads TU ON TK.TemplateUploadId = TU.Id
				INNER JOIN cmn.ReportPeriods RP ON TU.ReportPeriodId = RP.Id
			WHERE  TU.Status IN (N'InEffect')	AND Year = @Year

		SELECT DisplayText AS ContractStatus
			FROM cmn.ConfigTexts
			WHERE ConfigGroup ='ContractStatus';
	END
END
GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_TK02_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Webportal-dev
-- Create date: 
-- Description:	Download template TK01
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_TK02_Download]
	@ReportPeriodId uniqueidentifier
	--@UserId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;

	
	SELECT 
		@Year = Year
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;

	BEGIN
		SELECT DISTINCT
		  TK2.[MA_TTTM] ShoppingCenterNo
		  ,TK2.[TEN_TTTM] ShoppingCenterName
		  ,TK2.[MA_HD] ContractNo
		  ,TK2.[VI_TRI] Location
		  ,TK2.[GIAN_HANG] Store
		  ,TK2.[TEN_CHUOI] StoreChain
		  ,TK2.[DIEN_TICH_RENTROLL] AcreageOfRentroll
		  ,FORMAT(TK2.[NGAY_KET_THUC_HD_TREN_SAP],'dd/MM/yyyy') CompletionDateSAP
		  ,TK2.[DON_GIA_TIEN_THUE_TREN_SAP] RentalPriceSAP
		  ,TK2.[DON_GIA_PDV_TREN_SAP] ServiceFeeSAP
		  ,TK2.[THANG_TINH_CHI_TIEU] MonthOfTarget
		  ,TK2.DIEN_TICH_CHI_TIEU LeasedAcreageTarget
		  ,TK2.DON_GIA_TIEN_THUE_CHI_TIEU RentalPriceTarget
		  ,TK2.DON_GIA_PDV_CHI_TIEU ServiceFeeTarget
		  ,FORMAT(TK2.KE_HOACH_NGAY_BAT_DAU,'dd/MM/yyyy') StartPlanDate
		  ,FORMAT(TK2.KE_HOACH_NGAY_KET_THUC,'dd/MM/yyyy') EndPlanDate
		  ,TK2.DON_GIA_TIEN_THUE_NGAN_SACH RentalPriceOfPlan
	  FROM [dwh].[sy_V_BCVH_IMPORT_TK2] TK2
		WHERE
		TK2.NAM = @Year
		AND YEAR(TK2.[NGAY_KET_THUC_HD_TREN_SAP]) = @Year;
	END

	
END

GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_TK02_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_TK02_Upload]
	@ReportPeriodId uniqueidentifier 
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;

	SELECT 
		@Year = Year
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;

		SELECT 	Id
				,[No] AS ShoppingCenterNo
			FROM cmn.ShoppingCentres 
			WHERE IsDeleted = 0
		SELECT DISTINCT Location
			FROM [dwh].[sy_Dim_Rentroll]
END
GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_TTKD01_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_TTKD01_Download]
AS
BEGIN
	SELECT 	''[TenantType]
      ,'' [Business]
      ,'' [BestRating]
      ,''[GoodRating]
      ,'' [MediumRating]
      ,'' [LowRating]
      ,'' [Note]
	FROM cmn.ConfigTexts
	WHERE ConfigGroup LIKE 'HTGH%'
	
END
GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_TTKD02_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_TTKD02_Download]
	@ReportPeriodId uniqueidentifier, 
	@UserId uniqueidentifier
	AS
	BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
			@Year = Year,
			@Month = Month
		FROM [cmn].[ReportPeriods]
		WHERE Id = @ReportPeriodId;

	IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	BEGIN
	SELECT
			[MA_TTTM] ShoppingCenterNo
			,[TEN_TTTM] ShoppingCenterName
			,[MA_HD] ContractNo
			,[VI_TRI] Location
			,[GIAN_HANG] Store
			,[TINH_TRANG_GH] Status
			,[NGANH_HANG_CHINH] Business
			,[TTKD] Rating
			,[GHI_CHU] Note
			,[TANG]
		FROM [dwh].[sy_V_BCVH_IMPORT_TTKD2]
		WHERE NAM = @Year AND THANG = @Month
		ORDER BY [MA_TTTM],[MA_HD],[VI_TRI],[GIAN_HANG],[TANG];	
	   	SELECT distinct k.Business 
		FROM  [main].[TTKD1Details]	k
			LEFT JOIN [main].[TemplateUploads] TU ON K.TemplateUploadId = TU.Id
		WHERE Business <>''    AND TU.Status = 'InEffect'
			
	END
	ELSE
	BEGIN
		SELECT
				TTKD02.[MA_TTTM] ShoppingCenterNo
				,TTKD02.[TEN_TTTM] ShoppingCenterName
				,TTKD02.[MA_HD] ContractNo
				,TTKD02.[VI_TRI] Location
				,TTKD02.[GIAN_HANG] Store
				,TTKD02.[TINH_TRANG_GH] Status
				,TTKD02.[NGANH_HANG_CHINH] Business
				,TTKD02.[TTKD] Rating
				,TTKD02.[GHI_CHU] Note
				,TTKD02.[TANG]
			FROM [dwh].[sy_V_BCVH_IMPORT_TTKD2] TTKD02
				INNER JOIN IERP_BI_WEBPORTAL.[dbo].[udtf_GetManagementShoppingCenters](@UserId) S ON TTKD02.MA_TTTM = S.No
			WHERE TTKD02.NAM = @Year AND TTKD02.THANG = @Month
			ORDER BY TTKD02.[MA_TTTM],TTKD02.[MA_HD],TTKD02.[VI_TRI],TTKD02.[GIAN_HANG],TTKD02.[TANG];
		--WITH CTE AS(
  --      	SELECT top(1) Id
  --        	  FROM [main].[TemplateUploads]
  --        	  where ([Status] = 'InEffect' OR [Status] = 'Confirmed')
  --          	AND [Type] = 'TTKD01'
  --        	  order by ApproveDate desc
  --          	,Status desc
  --      ),
  --      cte1 as (
  --      	SELECT distinct(k.Business)
  --      	FROM  [main].[TTKD1Details]  k
  --        	  INNER JOIN CTE ON K.TemplateUploadId = CTE.Id
  --      	WHERE Business <>''
  --      )
  --    	SELECT Business
  --    	FROM cte1
		SELECT distinct k.Business 
		FROM  [main].[TTKD1Details]	k
			LEFT JOIN [main].[TemplateUploads] TU ON K.TemplateUploadId = TU.Id
		WHERE Business <>''    AND TU.Status = 'InEffect'
	END
	
END
GO
/****** Object:  StoredProcedure [dbo].[API_OperationReport_TTKD02_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Portal-dev
-- Create date: 
-- Description:	Export data for TTKD02 template
-- =============================================
CREATE PROCEDURE [dbo].[API_OperationReport_TTKD02_Upload]
	@ReportPeriodId uniqueidentifier, 
	@UserId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Year INT;
	DECLARE @Month INT;

	SELECT 
		@Year = Year,
		@Month = Month
	FROM
		[cmn].[ReportPeriods]
	WHERE Id = @ReportPeriodId;

	IF ([dbo].[udsf_IsAdmin](@UserId) = 1)
	BEGIN
			
		SELECT 	Id
				,[No] AS ShoppingCenterNo
			FROM cmn.ShoppingCentres
			WHERE IsDeleted = 0;

		
		SELECT distinct Business
			FROM dwh.sy_V_TTKD1Details
		--SELECT DISTINCT LOCATION
		--	FROM dwh.sy_Dim_Rentroll
		SELECT DisplayText AS Department
		FROM cmn.ConfigTexts
		WHERE ConfigGroup ='TTKD02Rating'
	
			
	END
	ELSE
	BEGIN
		
		SELECT 	Id
				,[No] AS ShoppingCenterNo
			FROM IERP_BI_WEBPORTAL.[dbo].[udtf_GetManagementShoppingCenters](@UserId);
		
			
		SELECT distinct Business
			FROM dwh.sy_V_TTKD1Details;
		--SELECT DISTINCT LOCATION
		--	FROM dwh.sy_Dim_Rentroll
		SELECT DisplayText AS Department
		FROM cmn.ConfigTexts
		WHERE ConfigGroup ='TTKD02Rating'
	END
END
GO
/****** Object:  StoredProcedure [dbo].[API_SA01Details_GetAllInEffect]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[API_SA01Details_GetAllInEffect] 
AS
BEGIN

	SELECT
		sa01.*
	FROM  main.SA01Details sa01
		OUTER APPLY (SELECT TOP 1 tu.*
                    FROM main.TemplateUploads tu
                    WHERE tu.IsDeleted = 0
						AND tu.Status = 'InEffect'
						AND tu.Type = 'SA01'
                    ORDER BY tu.ConfirmedAt DESC) AS tu
	WHERE sa01.IsDeleted = 0
		AND tu.Id = sa01.TemplateUploadId

END
GO
/****** Object:  StoredProcedure [dbo].[API_SA02Details_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_SA02Details_Download] 
	@ReportPeriodId uniqueidentifier

AS
BEGIN

	SELECT No 
	FROM  cmn.ShoppingCentres sc
	WHERE sc.IsDeleted = 0
	ORDER BY sc.No

END
GO
/****** Object:  StoredProcedure [dbo].[API_SA02Details_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[API_SA02Details_Upload]
AS
BEGIN
	SELECT DISTINCT id, No 	
		FROM cmn.ShoppingCentres
		WHERE IsDeleted =0
		ORDER BY No;
	SELECT DisplayText AS AccountableBy
		FROM cmn.ConfigTexts
		WHERE ConfigGroup ='KT11Type';
	SELECT DisplayText AS Project
		FROM cmn.ConfigTexts
		WHERE ConfigGroup ='SA02Project'
END
GO
/****** Object:  StoredProcedure [dbo].[API_ShoppingCenter_GetAllSTT_Download]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE  [dbo].[API_ShoppingCenter_GetAllSTT_Download]
	--@ReportPeriodId uniqueidentifier

AS 

BEGIN
	
	
	SELECT 	 ROW_NUMBER() OVER (ORDER BY No) AS STT
			,No 
			,Name
			,N'Đơn vị' AS AccountableBy
			
		FROM cmn.ShoppingCentres 
		WHERE IsDeleted = 0
	UNION ALL
	SELECT	'' AS STT
			,'' AS No
			,'' AS Name
			,'' AS AccountableBy
		FROM cmn.ConfigTexts
		WHERE ConfigGroup LIKE 'CAPEX01%'

END
GO
/****** Object:  StoredProcedure [dbo].[API_ShoppingCenter_Upload]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE  [dbo].[API_ShoppingCenter_Upload]

AS 

BEGIN

	
SELECT  No 
			
		FROM  cmn.ShoppingCentres sc
		WHERE sc.IsDeleted =0 
		ORDER BY sc.No	;
END
GO
/****** Object:  StoredProcedure [dbo].[API_ShoppingCentres_GetAll]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_ShoppingCentres_GetAll] 
AS
BEGIN

	SELECT
		*
	FROM  cmn.ShoppingCentres sc
	WHERE sc.IsDeleted = 0
	ORDER BY sc.No,
		sc.Name

END
GO
/****** Object:  StoredProcedure [dbo].[API_ShoppingCentres_GetAllClassifyForEveryMonth]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[API_ShoppingCentres_GetAllClassifyForEveryMonth] 
AS
BEGIN

	CREATE TABLE #classification
	(
		Classification NVARCHAR(50)
	)
	INSERT INTO #classification
	VALUES
	(N'Cho thuê mới' -- Name - nvarchar(50)
	    ),
	(N'Tái ký' -- Name - nvarchar(50)
	    )
	
	;WITH months(Month) AS
	(
		SELECT 1
		UNION ALL
		SELECT Month+1 
		FROM months
		WHERE Month < 12
	)

	SELECT
		sc.*,
		c.Classification,
		m.Month
	FROM  cmn.ShoppingCentres sc
		INNER JOIN months m ON 1 = 1 
		INNER JOIN #classification c ON 1 = 1
	WHERE sc.IsDeleted = 0
	ORDER BY c.Classification,
	    sc.No,
		sc.Name,
		m.Month

	DROP TABLE #classification
END 


GO
/****** Object:  StoredProcedure [dbo].[API_ShoppingCentres_GetAllForEveryMonth]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_ShoppingCentres_GetAllForEveryMonth] 
AS
BEGIN
	
	;WITH months(Month) AS
	(
		SELECT 1
		UNION ALL
		SELECT Month+1 
		FROM months
		WHERE Month < 12
	)

	SELECT
		sc.*,
		m.Month
	FROM  cmn.ShoppingCentres sc
		INNER JOIN months m ON 1 = 1 
	WHERE sc.IsDeleted = 0
	ORDER BY sc.No,
		sc.Name,
		m.Month

END 


GO
/****** Object:  StoredProcedure [dbo].[API_ShoppingCentres_GetAllForQuota]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_ShoppingCentres_GetAllForQuota] 
AS
BEGIN
	
	SELECT
		sc.*,
		q.Name AS QuotaType
	FROM  cmn.ShoppingCentres sc
		OUTER APPLY (
			SELECT
				* 
			FROM cmn.QuotaTypes q
			WHERE IsDeleted = 0 AND IsActive = 1 
		) AS q 
	WHERE sc.IsDeleted = 0
	ORDER BY sc.No,
		sc.Name,
		q.CreatedAt

END 


GO
/****** Object:  StoredProcedure [dbo].[API_ShoppingCentres_GetAllForQuotaForKT06]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_ShoppingCentres_GetAllForQuotaForKT06] 
AS
BEGIN
	
	SELECT
		sc.*,
		q.No AS BCQTCode,
		q.Name AS QuotaType
	FROM  cmn.ShoppingCentres sc
		OUTER APPLY (
			SELECT
				* 
			FROM cmn.QuotaTypes q
			WHERE IsDeleted = 0 AND IsActive = 1 
		) AS q 
	WHERE sc.IsDeleted = 0
	ORDER BY sc.No,
		sc.Name,
		q.SortOrder

END 

GO
/****** Object:  StoredProcedure [dbo].[API_ShoppingCentres_GetAllForSA03]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_ShoppingCentres_GetAllForSA03] 
AS
BEGIN

	SELECT
		*
	INTO #Configs
	FROM cmn.ConfigTexts
	WHERE IsDeleted = 0 
		AND ConfigGroup = 'ClassificationGroup' 
		ORDER BY ConfigOrder

	SELECT
		*
	FROM  cmn.ShoppingCentres sc
		OUTER APPLY (
			SELECT 
				cfg.DisplayText AS Classification,
				cfg.ConfigOrder
			FROM #Configs cfg
		) AS cfg
	WHERE sc.IsDeleted = 0
	ORDER BY cfg.ConfigOrder,
		sc.No,
		sc.Name

	DROP TABLE #Configs
END 
GO
/****** Object:  StoredProcedure [dbo].[API_TypeOfActivityDetails_GetAll]    Script Date: 8/5/2025 2:37:59 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[API_TypeOfActivityDetails_GetAll] 
AS
BEGIN

	SELECT 
		ActionName 
	FROM cmn.TypeOfActivityDetails 
	WHERE IsDeleted = 0 
	ORDER BY SortOrder

END 