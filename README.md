# i4twins

## how to run an test
1. set sql connection string in <b>`    appsettings.Development.json   `</b> file.
2. run these 2 command inside project dirctory 
	``` 
		add-migration init -s i4twins -p i4twins.Infrastructure.Persistance
    ``` 
	and then 
	```
		update-database
	```  
	.if you check your sql you should see database with all tables are created
4. run project you'll see swagger with list of apis