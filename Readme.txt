1) Set connection string in appsettings ETLDemo:ConnectionString and create DB(in my case "ETLDemo") in mssql.
2) After app run, DB scheme will be init.
3) /api/ETLImport/import  import to DB .csv file. Convert to UTC dates; Convert "Y" and "N" to "Yes" or "No"
4) /api/ETLImport/removed-duplicates remove duplicates from DB and provide file with duplicates records.
5) /api/TaxiTrips/highest-average-tip-pulocaton - find out which `PULocationId` (Pick-up location ID) has the highest tip_amount on average.
6) /api/TaxiTrips/top-100-distance - Find the top 100 longest fares in terms of `trip_distance`.
7) /api/TaxiTrips/top-100-longest-time - Find the top 100 longest fares in terms of time spent traveling.
8) Items 6 and 7 in the list may filter by `PULocationId`
9) 29889 records after removing duplicates.
10) For larger data files:
	- I will replace CsvHelper with a faster library, although it may require more development time.
	- Use streaming to read the CSV file.
	- Perform batch inserts to the database.
	- Add logic on the client device to split the CSV file into smaller files and send them in batches.
	- Provide some type of hash or unique key to prevent saving duplicates, avoiding the need to build huge intermediate lists in memory.
	- Process chunks in parallel to improve performance.