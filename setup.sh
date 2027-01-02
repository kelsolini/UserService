#!/bin/bash
set -e
tmp=$(mktemp -d)
trap 'rm -rf "$tmp"' EXIT

openssl genpkey -algorithm RSA -pkeyopt rsa_keygen_bits:2048 -out "$tmp/private.pem"
openssl rsa -in "$tmp/private.pem" -pubout -out "$tmp/public.pem"

dotnet user-secrets set "Jwt:PrivateKey" "$(base64 < "$tmp/private.pem" | tr -d '\n')" > /dev/null
dotnet user-secrets set "Jwt:PublicKey" "$(base64 < "$tmp/public.pem" | tr -d '\n')" > /dev/null
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5433;Database=auth_db;Username=postgres;Password=devpassord" > /dev/null

echo "Ferdig! Kjør: docker compose up -d && dotnet run"