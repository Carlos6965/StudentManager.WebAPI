using Microsoft.EntityFrameworkCore;
using StudentManager.WebAPI.Objects.Data.Builders;
using StudentManager.WebAPI.Objects.Models;

namespace StudentManager.WebAPI.Objects.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Professor> Professors { get; set; }
    public DbSet<Aluno> Alunos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ProfessorBuilder.Build(modelBuilder);
        AlunoBuilder.Build(modelBuilder);
    }
}