using pbl3.Models;

namespace pbl3.Dto;

public static class DtoExtensions {
    
    // Person Extensions
    public static PersonDto ToDto(this Person person) {
        return new PersonDto {
            CCCD = person.CCCD,
            HoTen = person.HoTen,
            DiaChi = person.DiaChi,
            SDT = person.SDT
        };
    }

    public static PersonDetailDto ToDetailDto(this Person person) {
        return new PersonDetailDto {
            CCCD = person.CCCD,
            HoTen = person.HoTen,
            DiaChi = person.DiaChi,
            SDT = person.SDT,
            Vehicles = person.Vehicles?.Select(v => v.ToDto()).ToList() ?? new(),
            Reports = person.Reports?.Select(r => r.ToSummaryDto()).ToList() ?? new()
        };
    }

    // Police Extensions
    public static PoliceDto ToDto(this Police police) {
        return new PoliceDto {
            Id = police.Id,
            CapBac = police.CapBac,
            SoThe = police.SoThe,
            DonVi = police.DonVi,
            Person = police.Person?.ToDto()
        };
    }

    public static PoliceDetailDto ToDetailDto(this Police police) {
        return new PoliceDetailDto {
            Id = police.Id,
            CapBac = police.CapBac,
            SoThe = police.SoThe,
            DonVi = police.DonVi,
            Person = police.Person?.ToDto(),
            Reports = police.Reports?.Select(r => r.ToSummaryDto()).ToList() ?? new()
        };
    }

    // Vehicle Extensions
    public static VehicleDto ToDto(this Vehicle vehicle) {
        return new VehicleDto {
            Id = vehicle.Id,
            BrandId = vehicle.BrandId,
            TypeId = vehicle.TypeId,
            OwnerId = vehicle.OwnerId,
            BrandName = vehicle.Brand?.Ten,
            TypeName = vehicle.Type?.Ten,
            OwnerName = vehicle.Owner?.HoTen
        };
    }

    public static VehicleDetailDto ToDetailDto(this Vehicle vehicle) {
        return new VehicleDetailDto {
            Id = vehicle.Id,
            BrandId = vehicle.BrandId,
            TypeId = vehicle.TypeId,
            OwnerId = vehicle.OwnerId,
            BrandName = vehicle.Brand?.Ten,
            TypeName = vehicle.Type?.Ten,
            OwnerName = vehicle.Owner?.HoTen,
            Owner = vehicle.Owner?.ToDto(),
            Brand = vehicle.Brand?.ToDto(),
            Type = vehicle.Type?.ToDto(),
            Reports = vehicle.Reports?.Select(r => r.ToSummaryDto()).ToList() ?? new()
        };
    }

    // Report Extensions
    public static ReportDto ToDto(this Report report) {
        return new ReportDto {
            Id = report.Id,
            PersonId = report.PersonId,
            PoliceId = report.PoliceId,
            VehicleId = report.VehicleId,
            NgayLap = report.NgayLap,
            DiaDiem = report.DiaDiem,
            TrangThai = report.TrangThai,
            TongPhat = report.TongPhat
        };
    }

    public static ReportDetailDto ToDetailDto(this Report report) {
        return new ReportDetailDto {
            Id = report.Id,
            PersonId = report.PersonId,
            PoliceId = report.PoliceId,
            VehicleId = report.VehicleId,
            NgayLap = report.NgayLap,
            DiaDiem = report.DiaDiem,
            TrangThai = report.TrangThai,
            TongPhat = report.TongPhat,
            Person = report.Person?.ToDto(),
            Police = report.Police?.ToDto(),
            Vehicle = report.Vehicle?.ToDto(),
            Violations = report.ReportInfos?.Select(ri => ri.Violation).Where(v => v != null).Select(v => v!.ToDto()).ToList() ?? new()
        };
    }

    public static ReportSummaryDto ToSummaryDto(this Report report) {
        return new ReportSummaryDto {
            Id = report.Id,
            NgayLap = report.NgayLap,
            DiaDiem = report.DiaDiem,
            TrangThai = report.TrangThai,
            TongPhat = report.TongPhat,
            PersonName = report.Person?.HoTen,
            PoliceName = report.Police?.Person?.HoTen,
            VehicleId = report.VehicleId,
            ViolationCount = report.ReportInfos?.Count ?? 0
        };
    }

    // Violation Extensions
    public static ViolationDto ToDto(this Violation violation) {
        return new ViolationDto {
            Id = violation.Id,
            MoTa = violation.MoTa,
            MucPhat = violation.MucPhat,
            DiemTru = violation.DiemTru
        };
    }

    public static ViolationDetailDto ToDetailDto(this Violation violation) {
        return new ViolationDetailDto {
            Id = violation.Id,
            MoTa = violation.MoTa,
            MucPhat = violation.MucPhat,
            DiemTru = violation.DiemTru,
            Reports = violation.ReportInfos?.Select(ri => ri.Report).Where(r => r != null).Select(r => r!.ToSummaryDto()).ToList() ?? new()
        };
    }    // ReportInfo Extensions
    public static ReportInfoDto ToDto(this ReportInfo reportInfo) {
        return new ReportInfoDto {
            Id = 0, // ReportInfo doesn't have Id, using composite key
            ReportId = reportInfo.ReportId,
            ViolationId = reportInfo.ViolationId,
            Violation = reportInfo.Violation?.ToDto(),
            Report = reportInfo.Report?.ToSummaryDto()
        };
    }

    // Brand Extensions
    public static BrandDto ToDto(this Brand brand) {
        return new BrandDto {
            Id = brand.Id,
            Ten = brand.Ten
        };
    }

    // Type Extensions
    public static TypeDto ToDto(this Models.Type type) {
        return new TypeDto {
            Id = type.Id,
            Ten = type.Ten
        };
    }
}
