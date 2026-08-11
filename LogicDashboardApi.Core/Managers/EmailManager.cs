using LogicDashboardApi.Core.DTOs;
using LogicDashboardApi.Core.Enums;
using LogicDashboardApi.Core.Interfaces.Managers;
using LogicDashboardApi.Core.Interfaces.Services;
using LogicDashboardApi.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace LogicDashboardApi.Core.Managers
{
    public class EmailManager : IEmailManager
    {
        private readonly IEmailService emailService;
        private readonly AppUrl _appUrl;
        private readonly ILoggerService<EmailManager> _loggerService;
        public EmailManager(IEmailService emailService, AppUrl appUrl
            //  ILoggerService<EmailManager> loggerService
            )
        {
            this.emailService = emailService;
            _appUrl = appUrl;
            //  _loggerService = loggerService;
        }

        public async Task<bool> SendLoginCode(AppUserDto user, string code, string subject)
        {
            var filecontent = System.IO.File.ReadAllText("EmailTemplates/LoginMail.html");
            filecontent = filecontent.Replace("##Code", code);
            filecontent = filecontent.Replace("##FirstName", user.FirstName);


            await emailService.Send(new EmailRequestModel
            {
                //Attachement = att,
                Body = filecontent,
                Subject = subject,
                DestinationEmail = new Dictionary<string, string>() { { user.Email, user.FirstName }
                    },

            });

            return true;

        }

        //public async Task<bool> ApprovalNotification(AppointmentConfirmationDto pipObject, AppUserDto LineManager, AppUserDto Employee, AppUserDto HRBPUser, string subject)
        //{
        //    try
        //    {
        //        //var approvalToken = new ApprovalTokenDto();
        //        //approvalToken.PIPId = confirmationObject.Id;
        //        //approvalToken.TokenId = Guid.NewGuid().ToString();
        //        //approvalToken.SentTo = LineManager.Email;
        //        //approvalToken.DateSent = DateTime.Now;
        //        //approvalToken.IsActive = true;


        //        var filecontent = System.IO.File.ReadAllText("EmailTemplates/Confirmations/CommencementMailToEmployee.html");
        //        filecontent = filecontent.Replace("##FNAME##", $"{Employee.FirstName}");
        //        filecontent = filecontent.Replace("##HRBPFNAME##", $"{HRBPUser.FirstName} {HRBPUser.LastName}");
        //        filecontent = filecontent.Replace("##EMPLOYEE##", $"{Employee.FirstName} {Employee.LastName}");




        //        await emailService.Send(new EmailRequestModel
        //        {
        //            //Attachement = att,
        //            Body = filecontent,
        //            Subject = subject,
        //            DestinationEmail = new Dictionary<string, string>() { { Employee.Email, Employee.FirstName }
        //            },
        //            Cc = new Dictionary<string, string>() { { LineManager.Email, LineManager.FirstName } }

        //        });

        //        return true;

        //    }
        //    catch (Exception ex)
        //    {
        //        _loggerService.LogError(ex);
        //        return false;
        //    }
        //}

        //public async Task<bool> NotifyLineMgerCreation(AppointmentConfirmationDto confirmationObject, AppUserDto LineManager, AppUserDto Employee, AppUserDto HRBPUser, string subject)
        //{
        //    try
        //    {
        //        //var approvalToken = new ApprovalTokenDto();
        //        //approvalToken.PIPId = confirmationObject.Id;
        //        //approvalToken.TokenId = Guid.NewGuid().ToString();
        //        //approvalToken.SentTo = LineManager.Email;
        //        //approvalToken.DateSent = DateTime.Now;
        //        //approvalToken.IsActive = true;


        //        var filecontent = System.IO.File.ReadAllText("EmailTemplates/Confirmations/HRBPCreateConfirmation.html");
        //        filecontent = filecontent.Replace("##FNAME##", $"{LineManager.FirstName}");
        //        filecontent = filecontent.Replace("##HRBPFNAME##", $"{HRBPUser.FirstName} {HRBPUser.LastName}");
        //        filecontent = filecontent.Replace("##EMPLOYEE##", $"{Employee.FirstName} {Employee.LastName}");




        //        await emailService.Send(new EmailRequestModel
        //        {
        //            //Attachement = att,
        //            Body = filecontent,
        //            Subject = subject,
        //            DestinationEmail = new Dictionary<string, string>() { { LineManager.Email, LineManager.FirstName }
        //            },
        //            Cc = new Dictionary<string, string>() { { Employee.Email, Employee.FirstName } }

        //        });

        //        return true;

        //    }
        //    catch (Exception ex)
        //    {
        //        _loggerService.LogError(ex);
        //        return false;
        //    }
        //}
        ////public async Task<bool> NotifyEmployee(AppointmentConfirmationDto confirmationObject, AppUserDto LineManager, AppUserDto Employee, AppUserDto HRBPUser, string subject)
        ////{
        ////    try
        ////    {
        ////        //var approvalToken = new ApprovalTokenDto();
        ////        //approvalToken.PIPId = confirmationObject.Id;
        ////        //approvalToken.TokenId = Guid.NewGuid().ToString();
        ////        //approvalToken.SentTo = LineManager.Email;
        ////        //approvalToken.DateSent = DateTime.Now;
        ////        //approvalToken.IsActive = true;


        ////        var filecontent = System.IO.File.ReadAllText("EmailTemplates/Confirmations/HRBPCreateConfirmation.html");
        ////        filecontent = filecontent.Replace("##FNAME##", $"{LineManager.FirstName}");
        ////        filecontent = filecontent.Replace("##HRBPFNAME##", $"{HRBPUser.FirstName} {HRBPUser.LastName}");
        ////        filecontent = filecontent.Replace("##EMPLOYEE##", $"{Employee.FirstName} {Employee.LastName}");




        ////        await emailService.Send(new EmailRequestModel
        ////        {
        ////            //Attachement = att,
        ////            Body = filecontent,
        ////            Subject = subject,
        ////            DestinationEmail = new Dictionary<string, string>() { { Employee.Email, Employee.FirstName }
        ////            },
        ////            //Cc = new Dictionary<string, string>() { {HRBPUser.Email,HRBPUser.FirstName } }

        ////        });

        ////        return true;

        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        _loggerService.LogError(ex);
        ////        return false;
        ////    }
        ////}
        //public async Task<bool> NotifyLineConfirmationUpdate(AppointmentConfirmationDto confirmationObject, AppUserDto LineManager, AppUserDto Employee, AppUserDto HRBPUser, string subject)
        //{
        //    try
        //    {
        //        //var approvalToken = new ApprovalTokenDto();
        //        //approvalToken.PIPId = confirmationObject.Id;
        //        //approvalToken.TokenId = Guid.NewGuid().ToString();
        //        //approvalToken.SentTo = LineManager.Email;
        //        //approvalToken.DateSent = DateTime.Now;
        //        //approvalToken.IsActive = true;


        //        var filecontent = System.IO.File.ReadAllText("EmailTemplates/Confirmations/HRBPUpdateConfirmation.html");
        //        filecontent = filecontent.Replace("##FNAME##", $"{LineManager.FirstName}");
        //        filecontent = filecontent.Replace("##HRBPFNAME##", $"{HRBPUser.FirstName} {HRBPUser.LastName}");
        //        filecontent = filecontent.Replace("##EMPLOYEE##", $"{Employee.FirstName} {Employee.LastName}");




        //        await emailService.Send(new EmailRequestModel
        //        {
        //            //Attachement = att,
        //            Body = filecontent,
        //            Subject = subject,
        //            DestinationEmail = new Dictionary<string, string>() { { LineManager.Email, LineManager.FirstName }
        //            },
        //            //Cc = new Dictionary<string, string>() { {HRBPUser.Email,HRBPUser.FirstName } }

        //        });

        //        return true;

        //    }
        //    catch (Exception ex)
        //    {
        //        _loggerService.LogError(ex);
        //        return false;
        //    }
        //}

        //public async Task<bool> NotifyEmployeeofLMFinalComment(AppointmentConfirmationDto pipObject, AppUserDto LineManager, AppUserDto Employee, AppUserDto HRBPUser, string subject)
        //{
        //    try
        //    {
        //        //var approvalToken = new ApprovalTokenDto();
        //        //approvalToken.PIPId = confirmationObject.Id;
        //        //approvalToken.TokenId = Guid.NewGuid().ToString();
        //        //approvalToken.SentTo = LineManager.Email;
        //        //approvalToken.DateSent = DateTime.Now;
        //        //approvalToken.IsActive = true;


        //        var filecontent = System.IO.File.ReadAllText("EmailTemplates/Confirmations/FinalLMReviewMail.html");
        //        filecontent = filecontent.Replace("##FNAME##", $"{Employee.FirstName}");
        //        filecontent = filecontent.Replace("##HRBPFNAME##", $"{HRBPUser.FirstName} {HRBPUser.LastName}");
        //        filecontent = filecontent.Replace("##EMPLOYEE##", $"{Employee.FirstName} {Employee.LastName}");




        //        await emailService.Send(new EmailRequestModel
        //        {
        //            //Attachement = att,
        //            Body = filecontent,
        //            Subject = subject,
        //            DestinationEmail = new Dictionary<string, string>() { { Employee.Email, Employee.FirstName }
        //            },
        //            Cc = new Dictionary<string, string>() { { LineManager.Email, LineManager.FirstName }, { HRBPUser.Email, HRBPUser.FirstName } }

        //        });

        //        return true;

        //    }
        //    catch (Exception ex)
        //    {
        //        _loggerService.LogError(ex);
        //        return false;
        //    }
        //}

        //public async Task<bool> NotifyNextToReview(AppointmentConfirmationDto confirmationObject, AppUserDto LineManager, AppUserDto Employee, AppUserDto HRBPUser, AppUserDto NextToReview, string subject)
        //{
        //    try
        //    {
        //        PIPStatus status;
        //        Enum.TryParse(confirmationObject.Status, out status);



        //        var filecontent = System.IO.File.ReadAllText("EmailTemplates/Confirmations/NotifyNextToApprove.html");
        //        filecontent = filecontent.Replace("##FNAME##", $"{NextToReview.FirstName}");
        //        filecontent = filecontent.Replace("##EMPLOYEE##", $"{Employee.FirstName} {Employee.LastName}");
        //        filecontent = filecontent.Replace("##LOGINURL##", $"{_appUrl.LoginUrl}");


        //        await emailService.Send(new EmailRequestModel
        //        {
        //            // Attachments = ms,
        //            AttachmentType = MailAttachmentType.PDF.ToString(),
        //            Body = filecontent,
        //            Subject = subject,
        //            DestinationEmail = new Dictionary<string, string>() { { NextToReview.Email, NextToReview.FirstName } },
        //            Cc = new Dictionary<string, string>() { { LineManager.Email, LineManager.FirstName }, { HRBPUser.Email, HRBPUser.FirstName } }



        //        });

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        _loggerService.LogError(ex);
        //        return false;
        //    }


        //}
    }
}
