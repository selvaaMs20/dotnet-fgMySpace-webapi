using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace FGLIAttendanceApp.Models
{
    public partial class FGDBContext : DbContext
    {
        public FGDBContext()
        {
        }

        public FGDBContext(DbContextOptions<FGDBContext> options)
            : base(options)
        {
        }

        public virtual DbSet<AppErrorLog> AppErrorLogs { get; set; }
        public virtual DbSet<AzureSqlmaintenanceLog> AzureSqlmaintenanceLogs { get; set; }
        public virtual DbSet<FgliBotErroLog> FgliBotErroLogs { get; set; }
        public virtual DbSet<FgliCategory> FgliCategories { get; set; }
        public virtual DbSet<FgliDepartmentCode> FgliDepartmentCodes { get; set; }
        public virtual DbSet<FgliErroLog> FgliErroLogs { get; set; }
        public virtual DbSet<FgliFunctionCode> FgliFunctionCodes { get; set; }
        public virtual DbSet<FgliLeaveType> FgliLeaveTypes { get; set; }
        public virtual DbSet<FgliLocation> FgliLocations { get; set; }
        public virtual DbSet<FgliSfapilog> FgliSfapilogs { get; set; }
        public virtual DbSet<FgliSubDepartmentCode> FgliSubDepartmentCodes { get; set; }
        public virtual DbSet<FgliUpsertAttendance> FgliUpsertAttendances { get; set; }
        public virtual DbSet<FgliUpsertAttendanceTemp> FgliUpsertAttendanceTemps { get; set; }
        public virtual DbSet<FgliUser> FgliUsers { get; set; }
        public virtual DbSet<FgliUserDevice> FgliUserDevices { get; set; }
        public virtual DbSet<FgliUserPhoto> FgliUserPhotos { get; set; }
        public virtual DbSet<FgliUsersArchival> FgliUsersArchivals { get; set; }
        public virtual DbSet<TrackErrorLog> TrackErrorLogs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=tcp:sapsfqasrv.database.windows.net,1433;Initial Catalog=sapsfqadb01;Persist Security Info=True;User ID=fgdbadmin;Password=M$SqLfG#Srv22;Column Encryption Setting=enabled;Connection Timeout=30;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppErrorLog>(entity =>
            {
                entity.HasKey(e => e.ErrorId);

                entity.ToTable("App_ErrorLog");

                entity.Property(e => e.ErrorId).HasColumnName("error_id");

                entity.Property(e => e.ApplicationParameters)
                    .HasColumnName("applicationParameters")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.CustomParameters)
                    .HasColumnName("customParameters")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.DateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("dateTime");

                entity.Property(e => e.DeviceParameters)
                    .HasColumnName("deviceParameters")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.Error).HasColumnName("error");

                entity.Property(e => e.StackTrace).HasColumnName("stackTrace");
            });

            modelBuilder.Entity<AzureSqlmaintenanceLog>(entity =>
            {
                entity.ToTable("AzureSQLMaintenanceLog");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.Command)
                    .HasMaxLength(4000)
                    .IsUnicode(false)
                    .HasColumnName("command");

                entity.Property(e => e.ExtraInfo)
                    .HasMaxLength(4000)
                    .IsUnicode(false);

                entity.Property(e => e.StatusMessage)
                    .HasMaxLength(1000)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<FgliBotErroLog>(entity =>
            {
                entity.ToTable("FGLI_Bot_ErroLogs");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.ErrorMessage)
                    .HasMaxLength(2000)
                    .HasColumnName("error_message");

                entity.Property(e => e.LogTime)
                    .HasColumnType("datetime")
                    .HasColumnName("log_time");

                entity.Property(e => e.LogTraceId)
                    .HasMaxLength(50)
                    .HasColumnName("log_trace_id");

                entity.Property(e => e.StackTrace)
                    .HasColumnName("stack_trace")
                    .UseCollation("Latin1_General_BIN2");
            });

            modelBuilder.Entity<FgliCategory>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("FGLI_Category");

                entity.Property(e => e.Category)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("category");

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("code");

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(50)
                    .HasColumnName("createdBy");

                entity.Property(e => e.CreatedDateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("createdDateTime");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.IsActive).HasColumnName("isActive");

                entity.Property(e => e.LastModifiedBy)
                    .HasMaxLength(50)
                    .HasColumnName("lastModifiedBy");

                entity.Property(e => e.LastModifiedDateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("lastModifiedDateTime");
            });

            modelBuilder.Entity<FgliDepartmentCode>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("FGLI_DepartmentCode");

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("code");

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(50)
                    .HasColumnName("createdBy");

                entity.Property(e => e.CreatedDateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("createdDateTime");

                entity.Property(e => e.Department)
                    .HasMaxLength(100)
                    .HasColumnName("department");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.IsActive).HasColumnName("isActive");

                entity.Property(e => e.LastModifiedBy)
                    .HasMaxLength(50)
                    .HasColumnName("lastModifiedBy");

                entity.Property(e => e.LastModifiedDateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("lastModifiedDateTime");
            });

            modelBuilder.Entity<FgliErroLog>(entity =>
            {
                entity.ToTable("FGLI_ErroLogs");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.ErrorMessage)
                    .HasMaxLength(2000)
                    .HasColumnName("error_message");

                entity.Property(e => e.LogTime)
                    .HasColumnType("datetime")
                    .HasColumnName("log_time");

                entity.Property(e => e.LogTraceId)
                    .HasMaxLength(50)
                    .HasColumnName("log_trace_id");

                entity.Property(e => e.Payload)
                    .IsUnicode(false)
                    .HasColumnName("payload");

                entity.Property(e => e.StackTrace)
                    .HasColumnName("stack_trace")
                    .UseCollation("Latin1_General_BIN2");
            });

            modelBuilder.Entity<FgliFunctionCode>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("FGLI_FunctionCode");

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("code");

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(50)
                    .HasColumnName("createdBy");

                entity.Property(e => e.CreatedDateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("createdDateTime");

                entity.Property(e => e.FunctionCode)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("functionCode");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.IsActive).HasColumnName("isActive");

                entity.Property(e => e.LastModifiedBy)
                    .HasMaxLength(50)
                    .HasColumnName("lastModifiedBy");

                entity.Property(e => e.LastModifiedDateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("lastModifiedDateTime");
            });

            modelBuilder.Entity<FgliLeaveType>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("FGLI_LeaveType");

                entity.Property(e => e.Id).ValueGeneratedOnAdd();

                entity.Property(e => e.LeavetypeCode)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("leavetype_code");

                entity.Property(e => e.LeavetypeFullcode)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("leavetype_fullcode");

                entity.Property(e => e.LeavetypeKeyword)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("leavetype_keyword");

                entity.Property(e => e.LeavetypeLeaveQnA)
                    .IsUnicode(false)
                    .HasColumnName("leavetype_leaveQnA");

                entity.Property(e => e.LeavetypeLeavebalancecontent)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("leavetype_leavebalancecontent");

                entity.Property(e => e.LeavetypeName)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("leavetype_name");

                entity.Property(e => e.LeavetypeShortcode)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("leavetype_shortcode");
            });

            modelBuilder.Entity<FgliLocation>(entity =>
            {
                entity.HasKey(e => e.ExternalCode);

                entity.ToTable("FGLI_Locations");

                entity.Property(e => e.ExternalCode)
                    .HasMaxLength(30)
                    .HasColumnName("externalCode")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(30)
                    .HasColumnName("createdBy");

                entity.Property(e => e.CreatedDateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("createdDateTime");

                entity.Property(e => e.CustLatitude)
                    .HasMaxLength(50)
                    .HasColumnName("cust_Latitude")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.CustLongitude)
                    .HasMaxLength(50)
                    .HasColumnName("cust_Longitude")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.CustRadiustoCover)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("cust_RadiustoCover");

                entity.Property(e => e.EffectiveEndDate)
                    .HasColumnType("datetime")
                    .HasColumnName("effectiveEndDate");

                entity.Property(e => e.EffectiveStartDate)
                    .HasColumnType("datetime")
                    .HasColumnName("effectiveStartDate");

                entity.Property(e => e.ExternalName)
                    .HasMaxLength(30)
                    .HasColumnName("externalName")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("id");

                entity.Property(e => e.LastModifiedBy)
                    .HasMaxLength(30)
                    .HasColumnName("lastModifiedBy");

                entity.Property(e => e.LastModifiedDateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("lastModifiedDateTime");

                entity.Property(e => e.LocationAddress)
                    .IsUnicode(false)
                    .HasColumnName("locationAddress");

                entity.Property(e => e.LocationCategory)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("locationCategory");

                entity.Property(e => e.LocationCity)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("locationCity");

                entity.Property(e => e.LocationPin)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("locationPin");

                entity.Property(e => e.LocationState)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("locationState");

                entity.Property(e => e.LocationStatus)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("locationStatus");
            });

            modelBuilder.Entity<FgliSfapilog>(entity =>
            {
                entity.ToTable("FGLI_SFAPILogs");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.Method)
                    .HasMaxLength(10)
                    .HasColumnName("method");

                entity.Property(e => e.RequestTime)
                    .HasColumnType("datetime")
                    .HasColumnName("request_time");

                entity.Property(e => e.RequestUri)
                    .HasMaxLength(500)
                    .HasColumnName("request_uri")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.StatusCode)
                    .HasMaxLength(10)
                    .HasColumnName("status_code");
            });

            modelBuilder.Entity<FgliSubDepartmentCode>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("FGLI_SubDepartmentCode");

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("code");

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(50)
                    .HasColumnName("createdBy");

                entity.Property(e => e.CreatedDateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("createdDateTime");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.IsActive).HasColumnName("isActive");

                entity.Property(e => e.LastModifiedBy)
                    .HasMaxLength(50)
                    .HasColumnName("lastModifiedBy");

                entity.Property(e => e.LastModifiedDateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("lastModifiedDateTime");

                entity.Property(e => e.SubDepartment)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("subDepartment");
            });

            modelBuilder.Entity<FgliUpsertAttendance>(entity =>
            {
                entity.ToTable("FGLI_UpsertAttendance");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.ActionTakenBy)
                    .HasMaxLength(100)
                    .HasColumnName("action_takenBy");

                entity.Property(e => e.ActionTakenByUserId)
                    .HasMaxLength(10)
                    .HasColumnName("action_takenBy_userId");

                entity.Property(e => e.ActionTakenOn)
                    .HasColumnType("datetime")
                    .HasColumnName("action_taken_on");

                entity.Property(e => e.CheckedOutManually).HasColumnName("checked_out_manually");

                entity.Property(e => e.CustLatitude)
                    .HasMaxLength(20)
                    .HasColumnName("cust_Latitude")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.CustLocationId)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("cust_LocationID")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.CustLongitude)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("cust_Longitude")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.CustSigninIp)
                    .HasMaxLength(50)
                    .HasColumnName("cust_SigninIP")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.CustSignoutIp)
                    .HasMaxLength(50)
                    .HasColumnName("cust_SignoutIP")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.EndTime)
                    .HasColumnType("datetime")
                    .HasColumnName("endTime");

                entity.Property(e => e.ExternalCode)
                    .HasMaxLength(20)
                    .HasColumnName("externalCode")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.IsApprovalReq).HasColumnName("isApprovalReq");

                entity.Property(e => e.LocationCode)
                    .HasMaxLength(50)
                    .HasColumnName("Location_Code");

                entity.Property(e => e.Reasons)
                    .HasMaxLength(500)
                    .HasColumnName("reasons");

                entity.Property(e => e.RequestFromMobileApp).HasColumnName("request_from_mobile_app");

                entity.Property(e => e.StartDate)
                    .HasColumnType("date")
                    .HasColumnName("startDate");

                entity.Property(e => e.StartTime)
                    .HasColumnType("datetime")
                    .HasColumnName("startTime");

                entity.Property(e => e.Status)
                    .HasMaxLength(50)
                    .HasColumnName("status");

                entity.Property(e => e.SyncedWithSf).HasColumnName("synced_With_SF");

                entity.Property(e => e.TimeType)
                    .HasMaxLength(20)
                    .HasColumnName("timeType");

                entity.Property(e => e.UserId)
                    .HasMaxLength(10)
                    .HasColumnName("userId")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.WorkAssignedModel)
                    .HasMaxLength(50)
                    .HasColumnName("Work_Assigned_Model");
            });

            modelBuilder.Entity<FgliUpsertAttendanceTemp>(entity =>
            {
                entity.ToTable("FGLI_UpsertAttendance_Temp");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.ActionTakenBy)
                    .HasMaxLength(100)
                    .HasColumnName("action_takenBy");

                entity.Property(e => e.ActionTakenByUserId)
                    .HasMaxLength(10)
                    .HasColumnName("action_takenBy_userId");

                entity.Property(e => e.ActionTakenOn)
                    .HasColumnType("datetime")
                    .HasColumnName("action_taken_on");

                entity.Property(e => e.CheckedOutManually).HasColumnName("checked_out_manually");

                entity.Property(e => e.CustLatitude)
                    .HasMaxLength(20)
                    .HasColumnName("cust_Latitude")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.CustLocationId)
                    .HasMaxLength(20)
                    .HasColumnName("cust_LocationID")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.CustLongitude)
                    .HasMaxLength(20)
                    .HasColumnName("cust_Longitude");

                entity.Property(e => e.CustSigninIp)
                    .HasMaxLength(50)
                    .HasColumnName("cust_SigninIP")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.CustSignoutIp)
                    .HasMaxLength(50)
                    .HasColumnName("cust_SignoutIP")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.EndTime)
                    .HasColumnType("datetime")
                    .HasColumnName("endTime");

                entity.Property(e => e.ExternalCode)
                    .HasMaxLength(20)
                    .HasColumnName("externalCode")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.IsApprovalReq).HasColumnName("isApprovalReq");

                entity.Property(e => e.LocationCode)
                    .HasMaxLength(50)
                    .HasColumnName("Location_Code");

                entity.Property(e => e.Reasons)
                    .HasMaxLength(500)
                    .HasColumnName("reasons");

                entity.Property(e => e.RequestFromMobileApp).HasColumnName("request_from_mobile_app");

                entity.Property(e => e.StartDate)
                    .HasColumnType("datetime")
                    .HasColumnName("startDate");

                entity.Property(e => e.StartTime)
                    .HasColumnType("datetime")
                    .HasColumnName("startTime");

                entity.Property(e => e.Status)
                    .HasMaxLength(50)
                    .HasColumnName("status");

                entity.Property(e => e.SyncedWithSf).HasColumnName("synced_With_SF");

                entity.Property(e => e.TimeType)
                    .HasMaxLength(20)
                    .HasColumnName("timeType");

                entity.Property(e => e.UserId)
                    .HasMaxLength(10)
                    .HasColumnName("userId")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.WorkAssignedModel)
                    .HasMaxLength(50)
                    .HasColumnName("Work_Assigned_Model");
            });

            modelBuilder.Entity<FgliUser>(entity =>
            {
                entity.HasKey(e => e.UserId)
                    .HasName("PK__FGLI_Use__B9BE370F3430554F");

                entity.ToTable("FGLI_Users");

                entity.Property(e => e.UserId)
                    .HasMaxLength(10)
                    .HasColumnName("user_id")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.AccessCode)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("access_code")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.ApiKey)
                    .HasMaxLength(100)
                    .HasColumnName("api_key")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.AssignedWorkModel)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("Assigned_Work_Model");

                entity.Property(e => e.AttendanceCheckinStage)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("attendance_checkin_stage");

                entity.Property(e => e.Bloodgrp).HasMaxLength(10);

                entity.Property(e => e.BusinessEmail)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("business_email")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.CognitiveErrorForSfImage).HasColumnName("cognitive_error_for_sf_image");

                entity.Property(e => e.DepartmentCode)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("departmentCode");

                entity.Property(e => e.Designation)
                    .HasMaxLength(30)
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.DeviceId)
                    .HasMaxLength(100)
                    .HasColumnName("device_id")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.DeviceType)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("device_type");

                entity.Property(e => e.Dob).HasColumnName("dob");

                entity.Property(e => e.EmerContName).HasMaxLength(50);

                entity.Property(e => e.EmerContNum).HasMaxLength(50);

                entity.Property(e => e.EmerContRel).HasMaxLength(50);

                entity.Property(e => e.EmpDesignation)
                    .HasMaxLength(100)
                    .HasColumnName("Emp_Designation");

                entity.Property(e => e.EmploymentEndDate)
                    .HasColumnType("datetime")
                    .HasColumnName("employment_end_date");

                entity.Property(e => e.EmploymentStartDate)
                    .HasColumnType("datetime")
                    .HasColumnName("employment_start_date");

                entity.Property(e => e.FgliCategory)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("fgli_category");

                entity.Property(e => e.FirstPhotoLocLat)
                    .HasMaxLength(50)
                    .HasColumnName("first_photo_loc_lat")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.FirstPhotoLocLong)
                    .HasMaxLength(50)
                    .HasColumnName("first_photo_loc_long")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.FunctionCode)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("functionCode");

                entity.Property(e => e.FunctionalManagerUserId)
                    .HasMaxLength(10)
                    .HasColumnName("functional_manager_userId")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.GenerateOtpAttempts).HasColumnName("generate_otp_attempts");

                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("id");

                entity.Property(e => e.IsFirstTime)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("is_firstTime");

                entity.Property(e => e.LastLoginAt).HasColumnType("datetime");

                entity.Property(e => e.LastOtpGeneratedAt)
                    .HasColumnType("datetime")
                    .HasColumnName("last_otp_generated_at");

                entity.Property(e => e.Location)
                    .HasMaxLength(20)
                    .HasColumnName("location")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.ManagerUserId)
                    .HasMaxLength(10)
                    .HasColumnName("manager_userId")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.MobileNumber)
                    .HasMaxLength(20)
                    .HasColumnName("mobile_number")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.OtpExpiryDate)
                    .HasColumnType("datetime")
                    .HasColumnName("otp_expiry_date");

                entity.Property(e => e.PersonId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("person_id")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.PhotoIdForSfImage).HasColumnName("photo_id_for_sf_image");

                entity.Property(e => e.RecordCreatedDate)
                    .HasColumnType("datetime")
                    .HasColumnName("record_created_date");

                entity.Property(e => e.RecordLastModifiedDate)
                    .HasColumnType("datetime")
                    .HasColumnName("record_last_modified_date");

                entity.Property(e => e.Roaming)
                    .HasMaxLength(20)
                    .HasColumnName("roaming")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.SubDepartmentCode)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("subDepartmentCode");

                entity.Property(e => e.UserName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("user_name")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.UserStatus)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("user_status");

                entity.Property(e => e.Wfh)
                    .HasMaxLength(20)
                    .HasColumnName("wfh")
                    .UseCollation("Latin1_General_BIN2");
            });

            modelBuilder.Entity<FgliUserDevice>(entity =>
            {
                entity.ToTable("FGLI_UserDevice");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.ApiKey)
                    .HasMaxLength(100)
                    .HasColumnName("api_key")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.DeviceId)
                    .HasMaxLength(100)
                    .HasColumnName("device_id")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.DeviceModel)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("device_model");

                entity.Property(e => e.DeviceType)
                    .HasMaxLength(20)
                    .HasColumnName("device_type");

                entity.Property(e => e.FcmToken)
                    .HasMaxLength(500)
                    .HasColumnName("fcm_token")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasColumnName("user_id")
                    .UseCollation("Latin1_General_BIN2");
            });

            modelBuilder.Entity<FgliUserPhoto>(entity =>
            {
                entity.ToTable("FGLI_UserPhotos");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasColumnName("created_date");

                entity.Property(e => e.ImageUrl)
                    .HasColumnName("imageUrl")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.ModifiedDate)
                    .HasColumnType("datetime")
                    .HasColumnName("modified_date");

                entity.Property(e => e.PersistentFaceId)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("persistentFaceId")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.SyncedWithSf).HasColumnName("synced_with_sf");

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasColumnName("user_id")
                    .UseCollation("Latin1_General_BIN2");
            });

            modelBuilder.Entity<FgliUsersArchival>(entity =>
            {
                entity.HasKey(e => e.UserId)
                    .HasName("PK__FGLI_User__Archival");

                entity.ToTable("FGLI_Users_Archival");

                entity.Property(e => e.UserId)
                    .HasMaxLength(10)
                    .HasColumnName("user_id")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.AccessCode)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("access_code")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.ApiKey)
                    .HasMaxLength(100)
                    .HasColumnName("api_key")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.AttendanceCheckinStage)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("attendance_checkin_stage");

                entity.Property(e => e.Bloodgrp).HasMaxLength(10);

                entity.Property(e => e.BusinessEmail)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("business_email")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.CognitiveErrorForSfImage).HasColumnName("cognitive_error_for_sf_image");

                entity.Property(e => e.DepartmentCode)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("departmentCode");

                entity.Property(e => e.Designation).HasMaxLength(30);

                entity.Property(e => e.DeviceId)
                    .HasMaxLength(100)
                    .HasColumnName("device_id")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.DeviceType)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("device_type");

                entity.Property(e => e.Dob).HasColumnName("dob");

                entity.Property(e => e.EmerContName).HasMaxLength(50);

                entity.Property(e => e.EmerContNum).HasMaxLength(50);

                entity.Property(e => e.EmerContRel).HasMaxLength(50);

                entity.Property(e => e.EmpDesignation)
                    .HasMaxLength(100)
                    .HasColumnName("Emp_Designation");

                entity.Property(e => e.EmploymentEndDate)
                    .HasColumnType("datetime")
                    .HasColumnName("employment_end_date");

                entity.Property(e => e.EmploymentStartDate)
                    .HasColumnType("datetime")
                    .HasColumnName("employment_start_date");

                entity.Property(e => e.FgliCategory)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("fgli_category");

                entity.Property(e => e.FirstPhotoLocLat)
                    .HasMaxLength(50)
                    .HasColumnName("first_photo_loc_lat")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.FirstPhotoLocLong)
                    .HasMaxLength(50)
                    .HasColumnName("first_photo_loc_long")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.FunctionCode)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("functionCode");

                entity.Property(e => e.FunctionalManagerUserId)
                    .HasMaxLength(10)
                    .HasColumnName("functional_manager_userId")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.GenerateOtpAttempts).HasColumnName("generate_otp_attempts");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.IsFirstTime)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("is_firstTime");

                entity.Property(e => e.LastLoginAt).HasColumnType("datetime");

                entity.Property(e => e.LastOtpGeneratedAt)
                    .HasColumnType("datetime")
                    .HasColumnName("last_otp_generated_at");

                entity.Property(e => e.Location)
                    .HasMaxLength(20)
                    .HasColumnName("location")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.ManagerUserId)
                    .HasMaxLength(10)
                    .HasColumnName("manager_userId")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.MobileNumber)
                    .HasMaxLength(20)
                    .HasColumnName("mobile_number")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.OtpExpiryDate)
                    .HasColumnType("datetime")
                    .HasColumnName("otp_expiry_date");

                entity.Property(e => e.PersonId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("person_id")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.PhotoIdForSfImage).HasColumnName("photo_id_for_sf_image");

                entity.Property(e => e.RecordCreatedDate)
                    .HasColumnType("datetime")
                    .HasColumnName("record_created_date");

                entity.Property(e => e.RecordLastModifiedDate)
                    .HasColumnType("datetime")
                    .HasColumnName("record_last_modified_date");

                entity.Property(e => e.Roaming)
                    .HasMaxLength(20)
                    .HasColumnName("roaming")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.SubDepartmentCode)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("subDepartmentCode");

                entity.Property(e => e.UserName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("user_name")
                    .UseCollation("Latin1_General_BIN2");

                entity.Property(e => e.UserStatus)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("user_status");

                entity.Property(e => e.Wfh)
                    .HasMaxLength(20)
                    .HasColumnName("wfh")
                    .UseCollation("Latin1_General_BIN2");
            });

            modelBuilder.Entity<TrackErrorLog>(entity =>
            {
                entity.ToTable("Track_Error_Logs");

                entity.Property(e => e.CreatedTimestamp).HasColumnType("datetime");

                entity.Property(e => e.ErrorMessage).IsUnicode(false);

                entity.Property(e => e.ErrorType)
                    .HasMaxLength(15)
                    .IsUnicode(false);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
