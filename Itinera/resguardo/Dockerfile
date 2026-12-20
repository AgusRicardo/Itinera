# La versión tiene que ser igual o mayor que la del servidor: pg_dump no lee servidores más nuevos.
ARG VERSION_POSTGRES=17
FROM postgres:${VERSION_POSTGRES}-alpine

RUN apk add --no-cache openssl tzdata

COPY comun.sh resguardar.sh restaurar.sh verificar.sh iniciar.sh /usr/local/lib/resguardo/
COPY tareas.cron /etc/crontabs/root

# En Windows, git puede guardar los scripts con fin de línea CRLF.
RUN sed -i 's/\r$//' /usr/local/lib/resguardo/*.sh /etc/crontabs/root \
    && chmod 755 /usr/local/lib/resguardo/*.sh \
    && mkdir -m 700 /tmp/resguardo \
    && ln -s /usr/local/lib/resguardo/resguardar.sh /usr/local/bin/resguardar \
    && ln -s /usr/local/lib/resguardo/restaurar.sh /usr/local/bin/restaurar \
    && ln -s /usr/local/lib/resguardo/verificar.sh /usr/local/bin/verificar

ENTRYPOINT ["/usr/local/lib/resguardo/iniciar.sh"]
