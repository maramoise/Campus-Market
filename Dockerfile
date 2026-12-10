# imaginea oficială .NET 10 SDK (Ubuntu 24.04); conține SDK-ul, deci se poate
# crea, compila și rula proiectul (dotnet new, dotnet watch, dotnet ef)
FROM mcr.microsoft.com/dotnet/sdk:10.0

# Copiem scriptul de pornire
COPY entrypoint.sh /usr/local/bin/entrypoint.sh
RUN chmod +x /usr/local/bin/entrypoint.sh

# Adăugăm instrumentele dotnet (de exemplu dotnet-ef) în PATH, pentru toate tipurile de shell
RUN echo 'export PATH="$PATH:/root/.dotnet/tools"' >> /root/.bashrc && \
    echo 'export PATH="$PATH:/root/.dotnet/tools"' >> /root/.profile && \
    echo 'export PATH="$PATH:/root/.dotnet/tools"' >> /etc/profile.d/dotnet-tools.sh

# Scriptul de pornire
ENTRYPOINT ["/usr/local/bin/entrypoint.sh"]
