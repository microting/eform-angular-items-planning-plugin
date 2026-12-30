// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace ItemsPlanning.Pn.Services.UploadedDataService
{
    using System.Threading.Tasks;
    using Infrastructure.Models;
    using Microsoft.AspNetCore.Mvc;
    using Microting.eFormApi.BasePn.Infrastructure.Models.API;

    public interface IUploadedDataService
    {
        Task<OperationDataResult<UploadedDatasModel>> Index(int itemCaseId);
        Task<OperationDataResult<UploadedDataModel>> Read(int selectedListItemCaseId);
        Task<OperationResult> Update(UploadedDataModel uploadedDataModel);
        Task<OperationResult> Delete(int id);
        Task<IActionResult> UploadUploadedDataPdf(UploadedDataPDFUploadModel pdfUploadModel);
        Task<IActionResult> DownloadUploadedDataPdf(string fileName);
    }
}