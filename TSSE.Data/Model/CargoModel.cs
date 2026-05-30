using System.ComponentModel.DataAnnotations;

namespace TSSE.Data.Model;

public class CargoModel
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public int RecordId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}

public class CargoToTrailerDefinitionModel
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public int RecordId { get; set; }

    /// <summary>
    /// Foreign Key to <see cref="CargoModel.RecordId"/>
    /// </summary>
    public int CargoId { get; set; }

    /// <summary>
    /// Foreign Key to <see cref="TrailerDefinitionModel.RecordId"/>
    /// </summary>
    public int TrailerDefinitionId { get; set; }

    public int CargoType { get; set; }
}

public class TrailerDefinitionModel
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public int RecordId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}

public class TrailerVariantModel
{
    public int RecordId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}

public class TrailerDefinitionVariantModel
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public int RecordId { get; set; }

    /// <summary>
    /// Foreign Key to <see cref="TrailerDefinitionModel.RecordId"/>
    /// </summary>
    public int TrailerDefinitionId { get; set; }

    /// <summary>
    /// Foreign Key to <see cref="TrailerVariantModel.RecordId"/>
    /// </summary>
    public int TrailerVariantId { get; set; }
}

public class CompanyModel
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public int CompanyId { get; set; }

    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public List<CompanyCargoModel> Cargos { get; set; } = new List<CompanyCargoModel>();
}

public class CompanyCargoModel
{
    public const string TableName = "CompanyCargo";

    /// <summary>
    /// Primary Key
    /// </summary>
    public int RecordId { get; set; }

    /// <summary>
    /// Foreign Key to <see cref="CompanyModel.CompanyId"/>
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// Foreign Key to <see cref="CargoModel.RecordId"/>
    /// </summary>
    public int CargoId { get; set; }
}

public class CityCompanyModel
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public int RecordId { get; set; }

    /// <summary>
    /// Foreign Key to <see cref="CityModel.CityId"/>
    /// </summary>
    public int CityId { get; set; }

    /// <summary>
    /// Foreign Key to <see cref="CompanyModel.CompanyId"/>
    /// </summary>
    public int CompanyId { get; set; }
}

public class CityModel
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public int CityId { get; set; }

    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
}

public class TruckModel
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public int TruckId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    public int Type { get; set; }
}

public class DistanceModel
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public int DistanceId { get; set; }

    public int SourceCityId { get; set; }
    
    public int SourceCompanyId { get; set; }
    
    public int DestinationCityId { get; set; }
    
    public int DestinationCompanyId { get; set; }
    
    public int Distance { get; set; }
    
    public int FerryTime { get; set; }
    
    public int FerryPrice { get; set; }
}