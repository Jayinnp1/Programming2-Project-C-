//==========================================================
// Student Number : S10270577B
// Student Name : Jay Tan Chee Leong
// Partner Name : Khoo Zhi Xian
//==========================================================



using PRG2_Assignment;

internal class Program
{
    static Dictionary<string, Airline> AirlineDict = new Dictionary<string, Airline>();
    static Dictionary<string, Flight> FlightDict = new Dictionary<string, Flight>();
    static Dictionary<string, BoardingGate> BoardingDict = new Dictionary<string, BoardingGate>();
    static Terminal terminal5 = new Terminal("T5");
    static Dictionary<string, string> BoardingGateDict = new Dictionary<string, string>();
    static Dictionary<string, string> SpecialRequestDict = new Dictionary<string, string>();

    private static void Main(string[] args)
    {
        LoadAirline(); //added for task 7/8
        DisplayFlightInfo(); // task 7/8
        LoadBoardingGates();
        

        Console.WriteLine("Loading Airlines...");
        Console.WriteLine("{0} Airlines Loaded!", AirlineDict.Count);
        Console.WriteLine("Loading Boarding Gates...");
        Console.WriteLine("{0} Boarding Gates Loaded!", BoardingDict.Count);
        Console.WriteLine("Loading Flights...");
        Console.WriteLine("{0} Flights Loaded!", FlightDict.Count);

        Console.WriteLine("\n\n\n\n\n");
        while (true)
        {

            
            DisplayMenu();

            int option;
            try
            {
                option = Convert.ToInt32(Console.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid option!");
                continue;
            }
            catch (OverflowException)
            {
                Console.WriteLine("Num too large");
                continue;
            }
            
            if (option == 0)
            {
                Console.WriteLine("Goodbye!");
                break;
            }
            else if (option == 1)
            {
                Console.WriteLine("============================================");
                Console.WriteLine("List of Flights for Changi Airport Terminal 5");
                Console.WriteLine("============================================");
                //Need Airline name //DONE
                Console.WriteLine("{0,-18}{1,-25}{2,-25}{3,-25}{4,-15}", "Flight Number", "Airline Name", "Origin", "Destination", "Expected Departure/Arrival Time");
                foreach (KeyValuePair<string, Flight> kvp in FlightDict)
                {
                    Flight flight = kvp.Value;
                    string airlineName = "Unknown";
                    foreach (var airline in AirlineDict.Values)
                    {
                        // Checks if the flight number starts with the airline code
                        if (flight.FlightNumber.StartsWith(airline.Code))
                        {
                            airlineName = airline.Name;
                            break;
                        }
                    }
                    string formattedTime = flight.ExpectedTime.ToString("MM/dd/yyyy hh:mm tt");

                    Console.WriteLine("{0,-18}{1,-25}{2,-25}{3,-25}{4,-15}", flight.FlightNumber, airlineName, flight.Origin, flight.Destination, formattedTime);
                }

            }
            else if (option == 2)
            {
                Console.WriteLine("============================================");
                Console.WriteLine("List of Boarding Gates for Changi Airport Terminal 5");
                Console.WriteLine("============================================");
                PrintBoardingGates();

            }
            else if (option == 3)
            {
                Console.WriteLine("============================================");
                Console.WriteLine("Assign a Boarding Gate to a Flight");
                Console.WriteLine("============================================");
                Console.WriteLine("Enter Flight Number: ");
                string fnum = Console.ReadLine();
                Console.WriteLine("Enter Boarding Gate Name: ");
                string bgname = Console.ReadLine().ToUpper();

                //make a new object
                //make a loop if flight num = key value pair
                foreach (KeyValuePair<string, Flight> kvp in FlightDict)
                {
                    if (fnum == kvp.Key)
                    {
                        Flight f1 = kvp.Value;
                        Console.WriteLine("Flight Number: {0}", f1.FlightNumber);
                        Console.WriteLine("Origin: {0}", f1.Origin);
                        Console.WriteLine("Destination: {0}", f1.Destination);
                        Console.WriteLine("Expected Time: {0}", f1.ExpectedTime);
                        if (f1.Status == "")
                        {
                            Console.WriteLine("Special Request Code: None");
                        }
                        else
                        {
                            Console.WriteLine("Special Request Code: {0}", f1.Status);
                        }

                        Console.WriteLine("Boarding Gate Name: {0}", bgname);
                        //suports ... TBD
                        if (BoardingDict.ContainsKey(bgname))
                        {
                            BoardingGate bg = BoardingDict[bgname];

                            Console.WriteLine("Supports DDJB: {0}", bg.SupportsDDJB);
                            Console.WriteLine("Supports CFFT: {0}", bg.SupportsCFFT);
                            Console.WriteLine("Supports LWTT: {0}", bg.SupportsLWTT);
                            BoardingGate boardingGate = new BoardingGate(bg.GateName, bg.SupportsCFFT,bg.SupportsDDJB,bg.SupportsLWTT,f1);
                        }

                        //populate terminal boarding gate dict, need the if statement goes here .Add(bgname,boardingGate)

                        Console.WriteLine("Would you like to update the status of the flight? (Y/N)");
                        string ynoption = Console.ReadLine();
                        if (ynoption == "Y")
                        {
                            Console.WriteLine("1. Delayed");
                            Console.WriteLine("2. Boarding");
                            Console.WriteLine("3. On Time");
                            Console.WriteLine("Please select the new status of the flight:");
                            int statusoption = Convert.ToInt32(Console.ReadLine());
                            //if (statusoption == 1)
                            //{
                            //    f1.Status = "Delayed";
                            //}
                            //else if (statusoption == 2)
                            //{
                            //    f1.Status = "Boarding";
                            //}
                            //else if (statusoption == 3)
                            //{
                            //    f1.Status = "On Time";
                            //}

                            
                            Console.WriteLine("Flight {0} has been assigned to Boarding Gate {1}!", f1.FlightNumber, bgname);// might need to add some logic as the boarding gate not associated to anything
                        }
                        else
                        {
                            Console.WriteLine("Not updated");
                        }

                    }
                }
                //use the dictionary to have the flight object 

                //using theat object to assess the fee(need to plus 300)

            }

            else if (option == 4)
            {

                bool continuetoaddflight = true;
                while (continuetoaddflight)
                {
                    Console.Write("Enter a Flight Number:");
                    string flightn = Console.ReadLine();
                    Console.Write("Enter Flight Origin:");
                    string originstr = Console.ReadLine();
                    Console.Write("Enter a Flight Destination:");
                    string desti = Console.ReadLine();
                    Console.Write("Enter the Flight Expected Departure/Arrival Time in [XX:XX] AM/PM:");


                    DateTime expectda;
                    while (true)
                    {
                        try
                        {
                            expectda = Convert.ToDateTime(Console.ReadLine());
                            break;
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Invalid formatting");
                        }
                    }

                    Console.Write("Enter Special Request Code (CFFT/DDJB/LWTT/None): ");
                    string code = Console.ReadLine();
                    //Flight newflight = null;
                    if (code == "LWTT")
                    {

                        LWTTFlight flight = new LWTTFlight(flightn, originstr, desti, expectda, code, 0);
                        FlightDict.Add(flightn, flight);
                    }
                    else if (code == "DDJB")
                    {
                        DDJBFlight flight = new DDJBFlight(flightn, originstr, desti, expectda, code, 0);
                        FlightDict.Add(flightn, flight);
                    }
                    else if (code == "CFFT")
                    {
                        CFFTFlight flight = new CFFTFlight(flightn, originstr, desti, expectda, code, 0);
                        FlightDict.Add(flightn, flight);
                    }
                    else
                    {
                        NORMFlight flight = new NORMFlight(flightn, originstr, desti, expectda, code);
                        FlightDict.Add(flightn, flight);
                    }
                    //terminal.Flights.Add(flightn, newFlight)
                    Console.WriteLine("Flight {0} has been added!", flightn);
                    string flightdata = $"{flightn},{originstr},{desti},{expectda},{code}\n";
                    File.AppendAllText("flights.csv", flightdata);


                    while (true)
                    {
                        Console.WriteLine("Would you like to add another Flight? [Y/N]:");
                        string anotherynoption = Console.ReadLine();
                        if (anotherynoption.ToUpper() == "Y")
                        {
                            break;
                        }
                        else if (anotherynoption.ToUpper() == "N")
                        {
                            continuetoaddflight = false;
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid input.");
                        }
                    }

                    //CREATE A NEW DICTIONARY TO SHOW ALL THE NEW FLIGHTS????(ASK CHER)
                    //display all flights that have been added
                }


            }

            else if (option == 5)
            {
                Console.WriteLine("============================================");
                Console.WriteLine("List of Airlines for Changi Airport Terminal 5");
                Console.WriteLine("============================================");


                Console.WriteLine("{0,-15}{1}", "Airline Code", "Airline Name"); // Title Airline Code and Name


                foreach (var airlineKvp in AirlineDict)
                {
                    var airline = airlineKvp.Value;
                    Console.WriteLine("{0,-15}{1}", airline.Code, airline.Name);
                    terminal5.AddAirline(airline);
                }

                Console.WriteLine("Enter Airline Code: ");
                string airlineCode = Console.ReadLine().ToUpper(); // In case of small letters

                if (AirlineDict.ContainsKey(airlineCode))
                {
                    Airline selectedAirline = AirlineDict[airlineCode];
                    Console.WriteLine("============================================");
                    Console.WriteLine($"List of Flights for {selectedAirline.Name}");
                    Console.WriteLine("============================================");
                    Console.WriteLine("{0,-18}{1,-25}{2,-25}{3,-25}{4,-15}", "Flight Number", "Airline Name", "Origin", "Destination", "Expected Departure/Arrival Time");

                    // Display only flights for the selected airline
                    foreach (KeyValuePair<string, Flight> kvp in FlightDict)
                    {
                        Flight flight = kvp.Value;
                        if (flight.FlightNumber.StartsWith(airlineCode)) // Check if the flight number starts with the airline code
                        {
                            string formattedTime = flight.ExpectedTime.ToString("MM/dd/yyyy hh:mm tt");
                            Console.WriteLine("{0,-18}{1,-25}{2,-25}{3,-25}{4,-15}", flight.FlightNumber, selectedAirline.Name, flight.Origin, flight.Destination, formattedTime);
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Invalid Airline Code.");
                }
            }

            else if (option == 6)
            {
                Console.WriteLine("============================================");
                Console.WriteLine("List of Airlines for Changi Airport Terminal 5");
                Console.WriteLine("============================================");

                Console.WriteLine("{0,-15}{1}", "Airline Code", "Airline Name");


                // Check if there are any airlines available
                if (AirlineDict == null || AirlineDict.Count == 0)
                {
                    Console.WriteLine("No airlines available.");
                    continue;
                }

                // Display the airline code and name for each airline
                Console.WriteLine("{0,-15}{1}", "Airline Code", "Airline Name");
                foreach (var airline in AirlineDict.Values)
                {
                    Console.WriteLine("{0,-15}{1}", airline.Code, airline.Name);
                }

                // Prompt the user to enter the airline code
                Console.WriteLine("Enter Airline Code: ");
                string airlineCode = Console.ReadLine().ToUpper(); // Convert to uppercase for consistency

                // Check if the entered airline code exists
                if (AirlineDict.ContainsKey(airlineCode))
                {
                    Airline selectedAirline = AirlineDict[airlineCode];
                    Console.WriteLine("============================================");
                    Console.WriteLine($"List of Flights for {selectedAirline.Name}");
                    Console.WriteLine("============================================");
                    Console.WriteLine("{0,-18}{1,-25}{2,-25}{3,-25}{4,-15}", "Flight Number", "Airline Name", "Origin", "Destination", "Expected Departure/Arrival Time");

                    // Display the flights for the selected airline
                    if (FlightDict != null)//use Terminal.Flights
                    {
                        foreach (var flight in FlightDict.Values)//Use Terminal.Flights
                        {
                            // Check if the flight number starts with the airline code
                            if (flight.FlightNumber.StartsWith(airlineCode))
                            {
                                string formattedTime = flight.ExpectedTime.ToString("dd/MM/yyyy h:mm:sstt");
                                Console.WriteLine("{0,-18}{1,-25}{2,-25}{3,-25}{4,-15}", flight.FlightNumber, selectedAirline.Name, flight.Origin, flight.Destination, formattedTime);
                            }
                        }
                    }

                    // Prompt user to choose a flight to modify or delete
                    Console.WriteLine("Choose an existing Flight to modify or delete:");
                    string flightNumberToModify = Console.ReadLine().ToUpper(); // Convert to uppercase for consistency

                    // Check if the entered flight number exists
                    if (FlightDict != null && FlightDict.ContainsKey(flightNumberToModify))//Use Terminal.Flights instead of FlightDict
                    {
                        Flight flightToModify = FlightDict[flightNumberToModify];

                        // Ask if the user wants to modify or delete the selected flight
                        Console.WriteLine("1. Modify Flight");
                        Console.WriteLine("2. Delete Flight");
                        Console.WriteLine("Choose an option: ");
                        int choice;
                        if (!int.TryParse(Console.ReadLine(), out choice))
                        {
                            Console.WriteLine("Invalid input. Please enter 1 or 2.");
                            continue;
                        }

                        if (choice == 1)
                        {
                            // Modify the selected flight
                            Console.WriteLine("1. Modify Basic Information");
                            Console.WriteLine("2. Modify Status");
                            Console.WriteLine("3. Modify Special Request Code");
                            Console.WriteLine("4. Modify Boarding Gate");
                            Console.WriteLine("Choose an option: ");
                            int modifyChoice;
                            if (!int.TryParse(Console.ReadLine(), out modifyChoice))
                            {
                                Console.WriteLine("Invalid input. Please enter a number between 1 and 4.");
                                continue;
                            }

                            if (modifyChoice == 1)
                            {
                                // Modify Basic Information (Origin, Destination, Time)
                                Console.Write("Enter new Origin: ");
                                string newOrigin = Console.ReadLine();
                                if (!string.IsNullOrEmpty(newOrigin)) flightToModify.Origin = newOrigin;

                                Console.Write("Enter new Destination: ");
                                string newDestination = Console.ReadLine();
                                if (!string.IsNullOrEmpty(newDestination)) flightToModify.Destination = newDestination;

                                Console.Write("Enter new Expected Departure/Arrival Time (dd/MM/yyyy HH:mm): ");
                                string newTime = Console.ReadLine();
                                if (!string.IsNullOrEmpty(newTime))
                                {
                                    try
                                    {
                                        flightToModify.ExpectedTime = Convert.ToDateTime(newTime);
                                    }
                                    catch (FormatException)
                                    {
                                        Console.WriteLine("Invalid date format.");
                                    }
                                }

                                // Display flight updated message
                                Console.WriteLine("Flight updated!");
                            }
                            else if (modifyChoice == 2) // Modify Status
                            {
                                // Prompt user to enter a new status
                                Console.WriteLine("Enter new Status (e.g., Scheduled, CFFT, etc.): ");
                                string newStatus = Console.ReadLine();

                                if (!string.IsNullOrEmpty(newStatus))
                                {
                                    flightToModify.Status = newStatus;  // Update status to user input
                                }
                                else
                                {
                                    flightToModify.Status = "Scheduled";  // Default status if no input
                                }

                                Console.WriteLine("Flight status updated!");
                            }
                            else if (modifyChoice == 3) // Modify Special Request Code
                            {
                                // Prompt user to enter a new special request code
                                Console.WriteLine("Enter new Special Request Code (or press Enter to leave as 'Not Provided'): ");
                                string newSpecialRequest = Console.ReadLine();

                                if (!string.IsNullOrEmpty(newSpecialRequest))
                                {
                                    flightToModify.Status = newSpecialRequest; // Update special request code
                                }
                                else
                                {
                                    flightToModify.Status = "Not Provided";  // Default if no input
                                }

                                Console.WriteLine("Flight Special Request Code updated!");
                            }
                            else if (modifyChoice == 4)
                            {
                                // Modify Boarding Gate
                                Console.WriteLine("Enter new Boarding Gate: ");
                                string newBoardingGate = Console.ReadLine();
                                if (!string.IsNullOrEmpty(newBoardingGate)) flightToModify.Status = newBoardingGate;

                                Console.WriteLine("Flight Boarding Gate updated!");
                            }

                            // Display Special Request Code if available
                            //if (SpecialRequestDict.ContainsKey(flightToModify.FlightNumber))
                            //{
                            //    Console.WriteLine("Special Request Code: " + SpecialRequestDict[flightToModify.FlightNumber]);
                            //}
                            //else
                            //{
                            //    Console.WriteLine("Special Request Code: Not Provided");
                            //}

                            //// Display Boarding Gate if available
                            //if (BoardingGateDict.ContainsKey(flightToModify.FlightNumber))
                            //{
                            //    Console.WriteLine("Boarding Gate: " + BoardingGateDict[flightToModify.FlightNumber]);
                            //}
                            //else
                            //{
                            //    Console.WriteLine("Boarding Gate: Unassigned");
                            //}
                            Console.WriteLine("Flight Number: " + flightToModify.FlightNumber);
                            Console.WriteLine("Airline Name: " + selectedAirline.Name);
                            Console.WriteLine("Origin: " + flightToModify.Origin);
                            Console.WriteLine("Destination: " + flightToModify.Destination);
                            Console.WriteLine("Expected Departure/Arrival Time: " + flightToModify.ExpectedTime.ToString("dd/MM/yyyy h:mm:sstt"));
                            Console.WriteLine("Status: " + flightToModify.Status);

                            if (SpecialRequestDict.ContainsKey(flightToModify.FlightNumber))
                            {
                                Console.WriteLine("Special Request Code: " + SpecialRequestDict[flightToModify.FlightNumber]);
                            }
                            else
                            {
                                Console.WriteLine("Special Request Code: Not Provided");
                            }

                            // Display Boarding Gate if available
                            if (BoardingGateDict.ContainsKey(flightToModify.FlightNumber))
                            {
                                Console.WriteLine("Boarding Gate: " + BoardingGateDict[flightToModify.FlightNumber]);
                            }
                            else
                            {
                                Console.WriteLine("Boarding Gate: Unassigned");
                            }
                        }
                        else if (choice == 2)
                        {
                            // Delete Flight
                            Console.WriteLine("Are you sure you want to delete this flight? [Y/N]");
                            string confirmation = Console.ReadLine().ToUpper();
                            if (confirmation == "Y")
                            {
                                FlightDict.Remove(flightNumberToModify);//Terminal.Flights.Remove(flightNumberToModify)
                                Console.WriteLine("Flight deleted successfully.");
                            }
                            else
                            {
                                Console.WriteLine("Flight not deleted.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice. Please enter 1 or 2.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Flight not found.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid Airline Code.");
                }

            }

            else if (option == 7)
            {
                Console.WriteLine("============================================");
                Console.WriteLine("Flight Schedule for Changi Airport Terminal 5");
                Console.WriteLine("============================================");
                //sort the generic collection
                //FlightDict.Sort(); convert to list then print out then sort then print
                //print out 
                Console.WriteLine("{0,-18}{1,-25}{2,-25}{3,-25}{4,-15}", "Flight Number", "Airline Name", "Origin", "Destination", "Expected Departure/Arrival Time");

                List<Flight> flightList = FlightDict.Values.ToList();

                flightList.Sort();

                foreach (Flight flight in flightList)
                {
                    string airlineName = "Unknown";
                    foreach (var airline in AirlineDict.Values)
                    {
                        if (flight.FlightNumber.StartsWith(airline.Code))
                        {
                            airlineName = airline.Name;
                            break;
                        }
                    }

                    Console.WriteLine("{0,-18}{1,-25}{2,-25}{3,-25}{4,-15}", flight.FlightNumber, airlineName, flight.Origin, flight.Destination, flight.ExpectedTime);
                }
            }
            else if (option == 8)
            {
                Console.WriteLine("============================================");
                Console.WriteLine("Process unassigned flights for Changi Airport Terminal 5");
                Console.WriteLine("============================================");
            }
            else if (option == 9) 
            {
                Console.WriteLine("============================================");
                Console.WriteLine("Prices of Airlines for Changi Airport Terminal 5");
                Console.WriteLine("============================================");

                Console.WriteLine("{0,-15}{1}", "Airline Code", "Airline Name");

                foreach (var airlineKvp in AirlineDict) //change to Airlines(in terminal class)
                {
                    var airline = airlineKvp.Value;
                    Console.WriteLine("{0,-15}{1}", airline.Code, airline.Name); // Display the airline code and name
                }
                double totalfee = 0.0;
                Dictionary<string, double>discount = new Dictionary<string, double>();
                Console.WriteLine("Enter Airline Code: ");
                string airlineCode = Console.ReadLine().ToUpper();
                int count=0;
                foreach (Flight flt in FlightDict.Values) //change to Flights.Values(in terminal class)
                {
                    if (flt.FlightNumber.StartsWith(airlineCode))//status should be scheduled.....
                    {
                        if (flt is DDJBFlight)
                        {
                            DDJBFlight dDJBFlight = flt as DDJBFlight;
                            if (dDJBFlight != null)
                            {
                                totalfee += dDJBFlight.CalculateFees();
                            }
                        }
                        else if (flt is CFFTFlight)
                        {
                            CFFTFlight cft = flt as CFFTFlight;
                            if (cft != null)
                            {
                                totalfee += cft.CalculateFees();
                            }
                        }
                        else if (flt is LWTTFlight)
                        {
                            LWTTFlight lwt = flt as LWTTFlight;
                            if (lwt != null)
                            {
                                totalfee += lwt.CalculateFees();
                            }
                        }
                        else
                        {
                            totalfee += flt.CalculateFees();
                        }
                        
                        count++;
                        //Console.WriteLine("Flight: {0} Charged: ${1}", flt.FlightNumber, flt.CalculateFees().ToString("F2"));
                    }
                }
                double dtotalfee = totalfee;

                
                if (count > 5)
                {
                    discount["Airlines with more than 5 flights"] = totalfee * 0.03;
                    //need to be in discount
                }
                else if (count%3==0) 
                {
                    discount["Every 3 flights"] = 350;
                }
                foreach (Flight flt in FlightDict.Values) //change to Flights.Values(in terminal class)
                {
                    if (flt.FlightNumber.StartsWith(airlineCode))
                    {
                        DateTime departureTime = flt.ExpectedTime;
                        DateTime discountStartTime = new DateTime(departureTime.Year, departureTime.Month, departureTime.Day, 11, 0, 0);
                        DateTime discountEndTime = new DateTime(departureTime.Year, departureTime.Month, departureTime.Day, 21, 0, 0);

                        if (departureTime < discountStartTime || departureTime > discountEndTime)
                        {
                            if (!discount.ContainsKey("Flights before 11AM or after 9PM"))
                            {
                                discount["Flights before 11AM or after 9PM"] = 0;
                            }
                            discount["Flights before 11AM or after 9PM"] += 110;
                        }
                        if (flt.Origin== "Dubai (DXB)" ||  flt.Origin=="Bangkok (BKK)" ||  flt.Origin=="Tokyo (NRT)")
                        {
                            if (!discount.ContainsKey("Flights from Dubai, Bangkok, or Tokyo"))
                            {
                                discount["Flights from Dubai, Bangkok, or Tokyo"] = 0;
                            }
                            discount["Flights from Dubai, Bangkok, or Tokyo"] += 25;
                        }
                        if (flt.Status == null)
                        {
                            if (!discount.ContainsKey("Flights without Special Request Codes"))
                            {
                                discount["Flights without Special Request Codes"] = 0;
                            }
                            discount["Flights without Special Request Codes"] += 50;
                        }
                    }
                }

                double totalDisount = discount.Values.Sum();
                dtotalfee -= totalDisount;

                Console.WriteLine("\n\n\n============================================");
                Console.WriteLine("Total charges for {0}", airlineCode);
                Console.WriteLine("============================================");
                Console.WriteLine("{0,-20}{1,-20}{2,-20}", "Total Price", "Discounted Price", "Discount Given");
                Console.WriteLine("{0,-20}{1,-20}{2,-20}", totalfee.ToString("C"), dtotalfee.ToString("C"), totalDisount.ToString("C"));


                Console.WriteLine("\n\nSubtotal of Discount Given:");
                foreach (KeyValuePair<string, double> dis in discount)
                {
                    Console.WriteLine("{0}: {1}", dis.Key, dis.Value.ToString("C"));
                }
                Console.WriteLine("\nTotal Discount: {0}", totalDisount.ToString("C"));

                //Console.WriteLine("TOTAL FEES: ${0}", totalfee.ToString("F2"));
                //put together all disount
                //only show total amount discount amount and the discount the airline got

            }

        }

    }


    static void LoadAirline()
    {
        string[] lines = File.ReadAllLines("airlines.csv");
        for (int i = 1; i < lines.Length; i++) // Skip header row
        {
            string line = lines[i];
            string[] parts = line.Split(',');
            string airname = parts[0];
            string aircode = parts[1];
       
            Airline airline = new Airline(airname, aircode);  // Create airline object

            if (!AirlineDict.ContainsKey(aircode)) // Add airline to the dictionary, Air Code as key
            {
                AirlineDict.Add(aircode, airline); // Use the airline code as the key
            }
            //if statement for terminal.Airlines.containskey(aircode)) terminal.Airliens.Add(aircode,airline);
        }
    }
    static void DisplayMenu()
    {
        Console.WriteLine("============================================");
        Console.WriteLine("Welcome to Changi Airport Terminal 5");
        Console.WriteLine("============================================");
        Console.WriteLine("1. List All Flights");
        Console.WriteLine("2. List Boarding Gates");
        Console.WriteLine("3. Assign a Boarding Gate to a Flight");
        Console.WriteLine("4. Create Flight");
        Console.WriteLine("5. Display Airline Flights");
        Console.WriteLine("6. Modify Flight Details");
        Console.WriteLine("7. Display Flight Schedule");
        Console.WriteLine("9. Calculate Fees for Airline");
        Console.WriteLine("0. Exit");
        Console.WriteLine();
        Console.WriteLine("Please select your option:");
    }

 
    static void LoadBoardingGates()
    {
        string[] lines = File.ReadAllLines("boardinggates.csv");

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(',');
            string gate = parts[0];
            bool ddjb = Convert.ToBoolean(parts[1]);
            bool cfft = Convert.ToBoolean(parts[2]);
            bool lwtt = Convert.ToBoolean(parts[3]);
            BoardingGate bg = new BoardingGate(gate, cfft, ddjb, lwtt, null);
            
            if (!BoardingDict.ContainsKey(gate))
            {
                BoardingDict.Add(gate, bg);
            }
            else
            {
                Console.WriteLine($"Warning: Duplicate gate '{gate}' found. Skipping.");
            }

        }
    }
    static void PrintBoardingGates()
    {
        Console.WriteLine("{0,-15}{1,-20}{2,-20}{3,-20}", "Gate Name", "DDJB", "CFFT", "LWTT");
        foreach (var kvp in BoardingDict) 
        {
            BoardingGate bgs = kvp.Value;
            Console.WriteLine("{0,-15}{1,-20}{2,-20}{3,-20}", bgs.GateName, bgs.SupportsDDJB, bgs.SupportsCFFT, bgs.SupportsLWTT);
            terminal5.AddBoardingGate(bgs);
        }
    }

    static void DisplayFlightInfo()
    {
        string[] lines = File.ReadAllLines("Flights.csv");
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            string[] parts = line.Split(',');
            string fn = parts[0];
            string o = parts[1];
            string d = parts[2];
            DateTime dt = Convert.ToDateTime(parts[3]);
            if (!FlightDict.ContainsKey(fn))
            {
                //Flight newFlight;
                if (parts[4] == "LWTT")
                {
                    //make the zero a variable
                    //newFlight = LWTTFlight(fn,o,d,dt,parts[4],0);
                    LWTTFlight flight = new LWTTFlight(fn, o, d, dt, parts[4], 0);
                    FlightDict.Add(fn, flight);
                }
                else if (parts[4] == "DDJB")
                {

                    DDJBFlight flight = new DDJBFlight(fn, o, d, dt, parts[4], 0);
                    FlightDict.Add(fn, flight);
                }
                else if (parts[4] == "CFFT")
                {

                    CFFTFlight flight = new CFFTFlight(fn, o, d, dt, parts[4], 0);
                    FlightDict.Add(fn, flight);
                }
                else
                {
                    NORMFlight flight = new NORMFlight(fn, o, d, dt, parts[4]);
                    FlightDict.Add(fn, flight);
                }
            }
            //Terminal.Flights.Add(fn,newflight)

            else 
            {
                continue;
            }
        }
    }
 
}