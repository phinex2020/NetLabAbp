# 先发布
# c:\users\administrator\desktop\netlab\yi.abp.net8\src\yi.abp.web\bin\release\net8.0\publish
# 构建image
# docker build -t yi-abp-web:latest -f DockerfileFast .
# 运行container

docker run -d `
--name yi-abp-container `
-p 8080:19001 `
-e ASPNETCORE_ENVIRONMENT=Production `
yi-abp-web


# 访问
http://localhost:8080/swagger/index.html