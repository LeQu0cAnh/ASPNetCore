var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// 1. Đưa UseStaticFiles lên TRƯỚC UseRouting
// Bộ xử lý này chuẩn nhất để stream video (hỗ trợ byte-range requests)
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// 2. Tạm thời vô hiệu hóa MapStaticAssets để tránh xung đột
// app.MapStaticAssets(); 

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
// 3. Tạm bỏ .WithStaticAssets();

app.Run();