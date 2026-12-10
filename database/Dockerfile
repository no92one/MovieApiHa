FROM mysql:8.4

# Scripts in this folder run once, when the data directory is empty
COPY init.sql /docker-entrypoint-initdb.d/01-init.sql
