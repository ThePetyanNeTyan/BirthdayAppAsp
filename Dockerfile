FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

#  опируем файлы проектов и решение
COPY BirthdayAppAsp/*.csproj BirthdayAppAsp/
COPY BirthdayApp.Db/*.csproj BirthdayApp.Db/
COPY *.sln ./

# ¬ыполн€ем восстановление пакетов по решению
RUN dotnet restore *.sln

#  опируем остальной исходный код
COPY . .

# —борка и публикаци€ веб-проекта (замените на им€ релевантного проекта)
RUN dotnet publish BirthdayAppAsp -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "BirthdayAppAsp.dll"]