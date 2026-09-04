using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using SCINTEGRAL.Models;

namespace SCINTEGRAL.Datos;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CATAL1> CATAL1s { get; set; }

    public virtual DbSet<CATAL1A> CATAL1As { get; set; }

    public virtual DbSet<CATAL2> CATAL2s { get; set; }

    public virtual DbSet<CATAL2A> CATAL2As { get; set; }

    public virtual DbSet<CATAL3> CATAL3s { get; set; }

    public virtual DbSet<CATAL4> CATAL4s { get; set; }

    public virtual DbSet<CATAL5> CATAL5s { get; set; }

    public virtual DbSet<CATAL9> CATAL9s { get; set; }

    public virtual DbSet<CATALL> CATALLs { get; set; }

    public virtual DbSet<CATALRMU> CATALRMUs { get; set; }

    public virtual DbSet<DATOS_FISCALE> DATOS_FISCALEs { get; set; }

    public virtual DbSet<MAIL> MAIL { get; set; }

    public virtual DbSet<RELOCRFOLIO> RELOCRFOLIOs { get; set; }

    public virtual DbSet<C4DescEstatus> C4DescEstatuses { get; set; }

    public virtual DbSet<C2A_DESC_TIPOSERVICIO> C2A_DESC_TIPOSERVICIOs { get; set; }

    public virtual DbSet<SCCATS_L> SCCATS_Ls { get; set; }

    public virtual DbSet<SCCATS_5> SCCATS_5s { get; set; }

    public virtual DbSet<CATAL2C> CATAL2Cs { get; set; }

    public DbSet<CATAL22> CATAL22s { get; set; }

    public DbSet<SCCATS_M> SCCATS_Ms { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=10.19.145.46,1433; Database=scintegral; User Id=usrJESUS; Password=J35u5N0r13g4!; Trusted_Connection=False; MultipleActiveResultSets=True; TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CATAL1>(entity =>
        {
            entity.HasKey(e => new { e.c1_division, e.c1_zona, e.c1_agencia, e.c1_poblacion, e.c1_ruta, e.c1_ciclo }).HasName("PK__CATAL1__348D351E75B79D86");
        });

        modelBuilder.Entity<CATAL1A>(entity =>
        {
            entity.HasIndex(e => e.Tipo, "IDX_CATAL1A_01").HasFillFactor(100);

            entity.Property(e => e.Division).IsFixedLength();
            entity.Property(e => e.Zona).IsFixedLength();
            entity.Property(e => e.Agencia).IsFixedLength();
            entity.Property(e => e.Poblacion).IsFixedLength();
            entity.Property(e => e.Ruta).IsFixedLength();
            entity.Property(e => e.Ciclo).IsFixedLength();
        });

        modelBuilder.Entity<CATAL2>(entity =>
        {
            entity.HasKey(e => e.c2s_rpu).HasName("PK__CATAL2__DAB6BF38C40E075E");

            entity.HasIndex(e => e.c2s_fecha_alta, "IDX_CATAL2_03").HasFillFactor(100);

            entity.HasIndex(e => e.c2s_tarifa, "IDX_CATAL2_04").HasFillFactor(100);

            entity.HasIndex(e => new { e.c2s_tarifa, e.c2s_empleado }, "IDX_CATAL2_05").HasFillFactor(100);

            entity.HasIndex(e => new { e.c2s_empleado, e.c2s_envio_recibo }, "IDX_CATAL2_06").HasFillFactor(100);

            entity.HasIndex(e => e.c2s_giro, "IDX_CATAL2_07").HasFillFactor(100);

            entity.HasIndex(e => e.c2s_envio_recibo, "IDX_CATAL2_1").HasFillFactor(100);

            entity.HasIndex(e => e.c2s_rpu, "IDX_CATAL2_10").HasFillFactor(100);

            entity.Property(e => e.c2s_cve_al_lecturista).IsFixedLength();
            entity.Property(e => e.c2s_empresa).IsFixedLength();
            entity.Property(e => e.c2s_envio_recibo).IsFixedLength();
            entity.Property(e => e.c2s_giro).IsFixedLength();
            entity.Property(e => e.c2s_giro_scian).IsFixedLength();
            entity.Property(e => e.c2s_hilos).IsFixedLength();
            entity.Property(e => e.c2s_iva).IsFixedLength();
            entity.Property(e => e.c2s_localizacion_med).IsFixedLength();
            entity.Property(e => e.c2s_rfc).IsFixedLength();
            entity.Property(e => e.c2s_tabest_am).IsFixedLength();
            entity.Property(e => e.c2s_taraux).IsFixedLength();
            entity.Property(e => e.c2s_tarifa).IsFixedLength();
            entity.Property(e => e.c2s_tarifa_dac).IsFixedLength();
            entity.Property(e => e.c2s_tarifa_t9).IsFixedLength();
            entity.Property(e => e.c2s_tipo_vi).IsFixedLength();
        });

        modelBuilder.Entity<CATAL2A>(entity =>
        {
            entity.Property(e => e.i2a_cli_distinguido).IsFixedLength();
        });

        modelBuilder.Entity<CATAL3>(entity =>
        {
            entity.HasKey(e => new { e.I3_NUMED, e.I3_CVMED, e.I3_STATUS, e.I3_RPU }).HasName("PK__CATAL3__DCC23EB61A7122F3");
        });

        modelBuilder.Entity<CATAL4>(entity =>
        {
            entity.HasKey(e => new { e.i4_rpu, e.i4_fecha_ade, e.i4_tipo_ade, e.i4_digito }).HasName("PK__CATAL4__026932BC13CC74C8");

            entity.HasIndex(e => e.i4_rpu, "idx_Nonclustered_CATAL4_i4_rpu").HasFillFactor(100);

            entity.Property(e => e.i4_car_cre).IsFixedLength();
        });

        modelBuilder.Entity<CATAL5>(entity =>
        {
            entity.Property(e => e.i5_agencia).IsFixedLength();
            entity.Property(e => e.i5_ciclo).IsFixedLength();
            entity.Property(e => e.i5_division).IsFixedLength();
            entity.Property(e => e.i5_folio).IsFixedLength();
            entity.Property(e => e.i5_poblacion).IsFixedLength();
            entity.Property(e => e.i5_ruta).IsFixedLength();
        });

        modelBuilder.Entity<CATAL9>(entity =>
        {
            entity.HasKey(e => new { e.i9_rpu, e.i9_fecha_fac, e.i9_tt_ade, e.i9_digito, e.i9_carcre, e.i9_motivo, e.i9_sufijo, e.i9_sts, e.i9_fecha_operacion }).HasName("PK__CATAL9__ECA5C52359462D0A");

            entity.HasIndex(e => new { e.i9_sts, e.i9_motivo, e.i9_sufijo }, "IDX_CATAL9_02").HasFillFactor(100);

            entity.HasIndex(e => new { e.i9_motivo, e.i9_sufijo, e.i9_sts, e.i9_fecha_ven }, "IDX_CATAL9_03").HasFillFactor(100);

            entity.HasIndex(e => new { e.i9_sts, e.i9_motivo, e.i9_sufijo }, "IDX_CATAL9_04").HasFillFactor(100);

            entity.HasIndex(e => new { e.i9_rpu, e.i9_fecha_fac, e.i9_tt_ade, e.i9_digito, e.i9_carcre, e.i9_motivo, e.i9_sufijo }, "IDX_CATAL9_05").HasFillFactor(100);

            entity.HasIndex(e => new { e.i9_rpu, e.i9_sufijo, e.i9_sts }, "IDX_CATAL9_06").HasFillFactor(100);
        });

        modelBuilder.Entity<CATALRMU>(entity =>
        {
            entity.HasIndex(e => e.RPU, "idx_Nonclustered_CATALRMU_RPU").HasFillFactor(100);

            entity.HasIndex(e => new { e.RPU, e.FECHA }, "idx_Nonclustered_CATALRMU_RPU_FECHA").HasFillFactor(100);
        });

        modelBuilder.Entity<DATOS_FISCALE>(entity =>
        {
            entity.HasKey(e => new { e.df_rpu, e.df_uso_cfdi, e.df_fecha_mod }).HasName("PK_DATFISCALES_01");

            entity.Property(e => e.df_cve_colonia).IsFixedLength();
            entity.Property(e => e.df_cve_estado).IsFixedLength();
            entity.Property(e => e.df_cve_municipio).IsFixedLength();
            entity.Property(e => e.df_fisica_moral).IsFixedLength();
            entity.Property(e => e.df_regimen_fiscal).IsFixedLength();
        });

        modelBuilder.Entity<MAIL>(entity =>
        {
            entity.HasIndex(e => e.MAIL1, "IDX_MAIL_01").HasFillFactor(100);

            entity.Property(e => e.FLAG_DENUNCIAS).IsFixedLength();
            entity.Property(e => e.FLAG_PUBLICIDAD).IsFixedLength();
            entity.Property(e => e.FLAG_QUEJAS_SUG).IsFixedLength();
            entity.Property(e => e.FLAG_REGISTRO).IsFixedLength();
        });

        modelBuilder.Entity<RELOCRFOLIO>(entity =>
        {
            entity.HasKey(e => new { e.RRF_RPU, e.RRF_AAAAMM, e.RRF_TIPO, e.RRF_DIGITO, e.RRF_FOLIO, e.RRF_SERIE }).HasName("PK__RELOCRFO__0CFFEB322380F230");

            entity.HasIndex(e => e.RRF_RPU, "idx_Nonclustered_RELOCRFOLIO_RRF_RPU").HasFillFactor(100);
        });

        modelBuilder.Entity<C4DescEstatus>(entity =>
        {
            entity.HasKey(e => e.Clave);
        });

        OnModelCreatingPartial(modelBuilder);

        modelBuilder.Entity<C2A_DESC_TIPOSERVICIO>(entity =>
        {
            entity.ToTable("C2A_DESC_TIPOSERVICIO", "dbo");

            entity.HasKey(e => e.CLAVE);

            entity.Property(e => e.DESCRIPCION)
                .HasMaxLength(255);
        });

        modelBuilder.Entity<SCCATS_L>(entity =>
        {
            entity.ToTable("SCCATS_L", "SCM");

            entity.HasNoKey();
        });

        modelBuilder.Entity<SCCATS_5>(entity =>
        {
            entity.ToTable("SCCATS_5", "SCM");

            entity.HasNoKey();
        });

        modelBuilder.Entity<CATAL2C>(entity =>
        {
            entity.ToTable("CATAL2C", "SCM");

            entity.HasKey(e => e.I2C_RPU);
        });

        modelBuilder.Entity<CATAL22>()
         .HasNoKey()
         .ToTable("CATAL22", "SCM");
       
        modelBuilder.Entity<SCCATS_M>()
         .HasNoKey()
         .ToTable("SCCATS_M", "SCM");
    }
    

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
