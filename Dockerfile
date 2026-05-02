FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY LoanApproval.AgenticAI.slnx ./
COPY src/LoanApproval.Domain/LoanApproval.Domain.csproj src/LoanApproval.Domain/
COPY src/LoanApproval.Application/LoanApproval.Application.csproj src/LoanApproval.Application/
COPY src/LoanApproval.Infrastructure/LoanApproval.Infrastructure.csproj src/LoanApproval.Infrastructure/
COPY src/LoanApproval.Blazor/LoanApproval.Blazor.csproj src/LoanApproval.Blazor/
COPY tests/LoanApproval.Tests/LoanApproval.Tests.csproj tests/LoanApproval.Tests/
RUN dotnet restore LoanApproval.AgenticAI.slnx

COPY . .
RUN dotnet publish src/LoanApproval.Blazor/LoanApproval.Blazor.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "LoanApproval.Blazor.dll"]
