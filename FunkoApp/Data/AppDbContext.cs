using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace FunkoApp.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext(options);