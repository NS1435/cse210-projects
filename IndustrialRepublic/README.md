Industrial Republic

Developer: Nate Stubbs
Course: CSE 210 — Programming with Classes
Language: C#
Framework: .NET 10.0
Project: Final Project

1. Project Overview

Industrial Republic is a console-based economic simulation set in the United States in 1836. The player assumes the role of a national economic administrator responsible for developing agriculture, mining, and manufacturing.

The purpose of the game is to develop a profitable national economy while improving the standard of living of the population. Players must manage limited financial resources, regional industrial capacity, commodity shortages, and manufacturing requirements.

The program was developed to demonstrate the four principles of object-oriented programming: abstraction, encapsulation, inheritance, and polymorphism.

2. Campaign Objectives

The player begins in January 1836 with:

* A national treasury of $25,000.
* A population of 15,130,000.
* Eight geographical regions.
* Twenty-eight geographical entries representing states and territories.
* Five existing industries.
* Five national commodities.

To win the campaign, the player must:

* Achieve a standard of living of at least 80 out of 100.
* Accumulate at least $100,000 in the national treasury.
* Maintain a positive monthly profit.
* Complete these objectives before the campaign deadline in January 1856.

The campaign ends in failure if the national treasury becomes negative or the deadline is reached without completing the objectives.

Players who successfully complete the campaign may continue developing their economy.

3. Running the Program

Requirements

* .NET 10.0 SDK
* A terminal or command prompt
* Visual Studio Code or another C# development environment (optional)

Instructions

Open a terminal in the IndustrialRepublic project directory.

Build the program:

dotnet build

Run the program:

dotnet run

4. Main Menu

Option	Action	Description
1	View Market	Displays commodity supply, demand, and shortages.
2	View Regions	Displays regional population, resources, and industries.
3	Construct Industry	Constructs a new industry in a selected region.
4	Upgrade Industry	Increases the level of an existing industry.
5	Advance Time	Simulates between one and twelve months.
6	Save Game	Saves the current campaign.
7	Load Game	Restores a saved campaign.
8	New Game	Restarts the campaign after confirmation.
0	Quit	Exits the program.

5. Geographical Organization

The United States is divided into eight regions to simplify economic management while maintaining geographical detail.

Region	Population	Starting Industries
New England	2,060,000	Textile Mill
Middle States	4,025,000	Iron Mine, Coal Mine
Chesapeake	1,750,000	None
South Atlantic	2,025,000	Cotton Farm
Old Northwest	2,150,000	Wheat Farm
Trans-Appalachia	1,500,000	None
Old Southwest	1,050,000	None
Western Territories	570,000	None
Total	15,130,000	5 Industries

Individual states store population and natural resource information. Regions combine this information to calculate their population and industrial capacity.

Industries are managed at the regional level rather than the state level.

Population figures and natural resource ratings are simplified values designed for the simulation.

6. Industries

The program contains three categories of industries: farms, mines, and factories.

Industry	Construction Cost	Monthly Production per Level	Monthly Operating Cost per Level	Base Upgrade Cost
Wheat Farm	$5,000	100 Wheat	$500	$2,000
Cotton Farm	$6,000	100 Cotton	$400	$2,500
Iron Mine	$8,000	50 Iron	$400	$3,000
Coal Mine	$8,000	80 Coal	$500	$3,000
Textile Mill	$10,000	50 Clothes	$700	$4,000

Increasing an industry’s level increases its production capacity and operating expenses.

The cost of an upgrade increases according to the current level of the industry.

Regional Industrial Capacity

Farms and mines are limited by the natural resources available within their region.

Industrial capacity is calculated by dividing the combined regional resource rating by 20 and rounding upward.

Maximum Capacity = Ceiling(Resource Rating / 20)

Factories are not restricted by local natural resource ratings because they obtain their materials from the national market.

Manufacturing

Textile mills require cotton to produce clothing.

Each level of a textile mill requires 100 units of cotton to produce 50 units of clothing per month.

Cotton Farm
     |
     v
Cotton Supply
     |
     v
Textile Mill
     |
     v
Clothing Supply
     |
     v
National Consumers

If a textile mill cannot obtain all its required cotton, it produces no clothing during that month but still incurs operating expenses.

7. National Market

The economy contains five commodities.

Commodity	Domestic Unit Price	Primary Use
Wheat	$8	Food
Cotton	$12	Textile manufacturing
Iron	$12	Consumer demand
Coal	$10	Heating
Clothes	$30	Clothing

Each commodity tracks:

* Supply
* Demand
* Available inventory
* Shortages
* Consumer sales
* Consumer satisfaction

Domestic consumers purchase available commodities at their normal prices.

Surplus commodities are exported at 20% of their domestic prices. Inventory is reset each month rather than carried forward.

8. Economic Simulation

Each month is simulated using the following process:

Calculate Consumer Demand
           |
           v
Reset Market Statistics
           |
           v
Produce Agricultural and Mineral Resources
           |
           v
Manufacture Finished Goods
           |
           v
Sell Commodities
           |
           v
Calculate Revenue and Expenses
           |
           v
Update National Treasury
           |
           v
Calculate Standard of Living
           |
           v
Check Campaign Objectives
           |
           v
Advance Calendar

Consumer Demand

Consumer demand is determined by the national population.

Population Units = Population / 1,000
Wheat Demand   = Ceiling(Population Units * 0.10)
Coal Demand    = Ceiling(Population Units * 0.05)
Clothes Demand = Ceiling(Population Units * 0.04)
Iron Demand    = Ceiling(Population Units * 0.02)

Cotton demand is determined by the requirements of textile mills rather than direct consumer demand.

National Finances

National revenue is generated through domestic commodity sales and exports.

Domestic Revenue = Consumer Sales * Commodity Price
Export Revenue = Surplus Inventory * Commodity Price * 0.20
Total Revenue = Domestic Revenue + Export Revenue
Monthly Profit = Total National Revenue - Operating Expenses
Treasury = Previous Treasury + Monthly Profit

Construction and upgrade costs are deducted from the treasury when the player makes an investment.

Standard of Living

The national standard of living is calculated using consumer satisfaction for three essential commodities.

Category	Commodity	Weight
Food	Wheat	50%
Heating	Coal	20%
Clothing	Clothes	30%

Consumer Satisfaction = Consumer Sales / Consumer Demand
Standard of Living = 100 * (
    0.50 * Wheat Satisfaction
  + 0.20 * Coal Satisfaction
  + 0.30 * Clothing Satisfaction
)

The player must balance profitable industrial development with the needs of the population.

9. Class Architecture

The program consists of nine classes.

Class	Responsibility
Program	Handles menus, user input, campaign messages, and initialization.
Economy	Coordinates the national economic simulation, finances, and campaign objectives.
Region	Manages regional industries and combines state information.
State	Stores population and natural resource information.
Good	Manages commodity production, consumption, sales, and shortages.
Industry	Defines common industrial attributes and behaviors.
Farm	Produces agricultural commodities.
Mine	Produces mineral commodities.
Factory	Consumes raw materials and produces finished goods.

Class Relationships

Program
   |
Economy
   |
   +----------------------+
   |                      |
 Region                  Good
   |
   +----------------------+
   |                      |
 State                 Industry
                       (Abstract)
                          |
               +----------+----------+
               |          |          |
              Farm       Mine      Factory

10. Object-Oriented Programming Principles

Abstraction

Abstraction allows complex processes to be represented through simpler classes and methods.

Each class in Industrial Republic represents a specific part of the economic simulation. For example, the Good class manages commodity transactions, while the Region class calculates regional population and resource capacity.

The Economy class coordinates these responsibilities without needing to perform every calculation itself.

Encapsulation

Encapsulation protects information by storing attributes privately and providing controlled access through public methods.

For example, the national treasury is stored in a private attribute named _funds inside the Economy class.

Other classes cannot directly change the treasury. Instead, they must interact with the Economy class through methods such as Construct(), Upgrade(), and SimulateMonth().

Inheritance

Inheritance allows related classes to share attributes and methods through a parent class.

The Farm, Mine, and Factory classes inherit from the abstract Industry class.

public class Farm : Industry

The Industry class stores shared information, including industry names, production rates, development levels, operating expenses, and upgrade costs.

This reduces repeated code and makes industrial behavior easier to maintain.

Polymorphism

Polymorphism allows objects from different classes to respond to the same method call in different ways.

The Industry class defines an abstract production method.

public abstract void Produce(Dictionary<string, Good> goods);

Farm, Mine, and Factory each provide their own implementation of this method.

Farms and mines produce commodities directly, while factories must first consume raw materials.

The Economy class can manage these different industries through a single collection of Industry objects.

List<Industry> industries = GetIndustries();

It can then call the same production method for different industry types.

industry.Produce(_goods);

The appropriate implementation is selected according to the object’s actual class.

11. Save and Load System

The program saves campaign information in a text file named:

campaign_save.txt

The first line contains the national treasury, current month, current year, and victory status.

Each additional line contains an industry’s regional index, name, and development level.

Example:

25000|1|1836|False
0|Textile Mill|1
1|Iron Mine|1
1|Coal Mine|1
3|Cotton Farm|1
4|Wheat Farm|1

When loading a campaign, the program validates the saved information before replacing the current economy.

Invalid industry names, regional indexes, industry levels, campaign dates, and excessive regional industrial capacity are rejected.

Monthly market statistics are recalculated when the player advances time after loading.

12. Error Handling

The program includes validation and error handling for:

* Invalid menu selections.
* Non-numerical input.
* Invalid regional selections.
* Invalid industry selections.
* Insufficient construction and upgrade funds.
* Regional resource capacity restrictions.
* Invalid numbers of months to simulate.
* Missing or corrupted save files.
* Actions attempted after campaign failure.

File operations use try-catch statements to prevent ordinary saving and loading errors from terminating the program.

13. Testing

The program is designed to be tested through normal gameplay and controlled save files.

Testing covers:

* Program compilation and startup.
* Main menu navigation.
* Starting population and industries.
* Monthly economic calculations.
* Commodity production and shortages.
* Industrial construction and upgrades.
* Regional capacity restrictions.
* Insufficient funds.
* Save and load functionality.
* Invalid user input.
* Calendar progression.
* Bankruptcy.
* Campaign deadlines.
* Campaign victory.
* Continued gameplay after victory.
* Corrupted save-file rejection.
* Normal program termination.

Expected Starting Economy Results

Advancing one month without making any investments should produce the following results:

Statistic	Expected Result
Date	February 1836
Revenue	$3,700
Operating Expenses	$2,500
Monthly Profit	$1,200
National Treasury	$26,200
Standard of Living	7.89/100

These values provide a reference for verifying that the economic simulation operates correctly.

14. Project File Structure

IndustrialRepublic/
|
+-- IndustrialRepublic.csproj
+-- Program.cs
+-- Economy.cs
+-- Region.cs
+-- State.cs
+-- Good.cs
+-- Industry.cs
+-- Farm.cs
+-- Mine.cs
+-- Factory.cs
+-- README.md

The campaign_save.txt file is generated when the player saves a campaign.

15. Current Limitations

Industrial Republic is a simplified economic simulation developed as an introductory object-oriented programming project.

The program currently uses:

* Fixed commodity prices.
* Fixed population values.
* Simplified historical resource ratings.
* A single national market.
* Immediate industrial construction and upgrades.
* Monthly inventory resets.
* Simplified consumer demand.
* All-or-nothing manufacturing production.

The program does not attempt to reproduce every aspect of the historical United States economy.

16. Potential Future Development

Possible future improvements include:

* Dynamic commodity prices based on supply and demand.
* Population growth and migration.
* Regional commodity markets.
* Transportation and infrastructure.
* Additional industries and manufacturing chains.
* Natural resource discovery.
* Resource depletion.
* Government taxation and expenditures.
* Historical economic events.
* Industrial construction times.
* More detailed economic statistics.
* A graphical user interface.

These features could be developed by expanding the existing classes or introducing additional classes.

17. Conclusion

Industrial Republic combines economic simulation with object-oriented programming. The project demonstrates how multiple classes can interact to represent a larger system while maintaining separate responsibilities.

The program applies abstraction, encapsulation, inheritance, and polymorphism to create a playable economic simulation with industrial development, commodity production, financial management, campaign objectives, and persistent saved games.

The primary goal of this project is to demonstrate the practical application of object-oriented programming through a functional and expandable economic simulation.