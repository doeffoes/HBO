.PHONY: build start create, ship, test, format

build:
	@python bin/setup.py

start:
	@python bin/startup.py

create:
	@python bin/create_component.py $(args)

ship:
	@python bin/ship_project.py

test:
	@python bin/test_project.py

format:
	@python bin/format_project.py