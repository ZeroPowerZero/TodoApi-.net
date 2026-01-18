using Microsoft.EntityFrameworkCore;

class TodoDb : DbContext
{
    public TodoDb(DbContextOptions<TodoDb> option) : base(option) { }

    public DbSet<Todo> Todos => Set<Todo>();
}