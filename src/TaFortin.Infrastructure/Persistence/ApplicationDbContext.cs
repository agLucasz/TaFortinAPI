using Microsoft.EntityFrameworkCore;
using TaFortin.Domain.Entities;

namespace TaFortin.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
        public DbSet<Exercise> Exercises => Set<Exercise>();
        public DbSet<Workout> Workouts => Set<Workout>();
        public DbSet<WorkoutExercise> WorkoutExercises => Set<WorkoutExercise>();
        public DbSet<WorkoutSet> WorkoutSets => Set<WorkoutSet>();
        public DbSet<WorkoutSession> WorkoutSessions => Set<WorkoutSession>();
        public DbSet<WorkoutSessionExercise> WorkoutSessionExercises => Set<WorkoutSessionExercise>();
        public DbSet<WorkoutSessionSet> WorkoutSessionSets => Set<WorkoutSessionSet>();
        public DbSet<Food> Foods => Set<Food>();
        public DbSet<MealPlan> MealPlans => Set<MealPlan>();
        public DbSet<Meal> Meals => Set<Meal>();
        public DbSet<MealItem> MealItems => Set<MealItem>();
        public DbSet<FoodLog> FoodLogs => Set<FoodLog>();
        public DbSet<FoodServing> FoodServings => Set<FoodServing>();
        public DbSet<WaterLog> WaterLogs => Set<WaterLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
