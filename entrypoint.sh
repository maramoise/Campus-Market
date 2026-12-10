#!/bin/sh
# Adăugăm instrumentele dotnet în PATH
export PATH="/root/.dotnet/tools:$PATH"

# Dacă nu se primește nicio comandă, se pornește un shell interactiv (cu PATH setat)
if [ $# -eq 0 ]; then
    exec /bin/sh
else
    # Se execută comanda primită de entrypoint
    exec "$@"
fi
