# Этап сборки
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Копируем проект и восстанавливаем зависимости
COPY *.csproj .
RUN dotnet restore

# Копируем остальные файлы и собираем
COPY . .
RUN dotnet publish -c Release -o /app

# Финальный образ с рантаймом
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Копируем опубликованное приложение
COPY --from=build /app .

# Указываем переменные окружения (если нужно задать значения по умолчанию)
ENV ASPNETCORE_URLS=http://+:5250 \
    DOTNET_ENVIRONMENT=Production

# Порт, который будет использовать контейнер
EXPOSE 5250
EXPOSE 7191

# Точка входа
ENTRYPOINT ["dotnet", "TrubaDure.dll"]