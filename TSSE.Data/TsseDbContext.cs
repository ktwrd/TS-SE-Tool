using Microsoft.EntityFrameworkCore;
using TSSE.Data.Model;

namespace TSEE.Data;

public class TsseDbContext : DbContext
{
    public DbSet<CargoModel> Cargos { get; set; }
    public DbSet<CargoToTrailerDefinitionModel> CargoToTrailerDefinitions { get; set; }
    public DbSet<TrailerDefinitionModel> TrailerDefinitions { get; set; }
    public DbSet<TrailerVariantModel> TrailerVariants { get; set; }
    public DbSet<TrailerDefinitionVariantModel> TrailerDefinitionVariantRelations { get; set; }
    public DbSet<CompanyModel> Companies { get; set; }
    public DbSet<CompanyCargoModel> CompanyCargoRelations { get; set; }
    public DbSet<CityCompanyModel> CityCompanyRelations { get; set; }
    public DbSet<CityModel> Cities { get; set; }
    public DbSet<TruckModel> Trucks { get; set; }
    public DbSet<DistanceModel> Distances { get; set; }
}
