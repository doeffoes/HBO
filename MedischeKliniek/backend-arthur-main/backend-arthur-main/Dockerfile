FROM ubuntu:latest

WORKDIR /app

ADD . /app

# add a test.db file
RUN touch test.db

RUN apt-get update

RUN apt-get -y install sqlite3

# run the sql creation file in the test.db
# polute the database with add_prescriptions.sql file
RUN sqlite3 test.db ".read ./database_setup/sqllite/creation.sql"
RUN sqlite3 test.db ".read ./database_setup/sqllite/add_prescriptions.sql"

# install python and make a alias so python -> python3
RUN apt-get update && apt-get install -y python3 python3-pip
RUN ln -s /usr/bin/python3 /usr/bin/python

# install make so i can excute the make commands in the makefile
RUN apt-get -y install make
RUN make build
