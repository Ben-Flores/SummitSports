INSERT INTO Position
(PositionID, PositionTitle)
VALUES
(1000, 'Manager'),
(1001, 'Employee'),
(1002, 'Customer');

INSERT INTO Person
(PersonID, NameFirst, NameLast, Address1, City, State, Zipcode)
VALUES
(1000, 'Marcus', 'Green', '1550 Carnegie St', 'Houston', 'TX', '77001'),
(1001, 'Daenae', 'Corell', '676 Reacker Blvd', 'Pasadena', 'TX', '77015'),
(1002, 'Mikael', 'Braun', '7815 Woodrow Ct', 'Baytown', 'TX', '77520');

INSERT INTO SecurityQuestions
(QuestionID, SetID, QuestionPrompt)
VALUES
(100, 1, 'What is your hometown''s name?'),
(101, 1, 'What was the make of your first car?' ),
(102, 1, 'What city were you born in?'),
(103, 2, 'What was your first pet''s name?' ),
(104, 2, 'What is your oldest sibling''s middle name?'),
(105, 2, 'What is your mother''s maiden name?'),
(106, 3, 'What is your favorite food?'),
(107, 3, 'What is your favorite movie?'),
(108, 3, 'What is your favorite security question?');

INSERT INTO Logon
(LogonID, PersonID, LogonName, Password, FirstChallengeQuestion, FirstChallengeAnswer, SecondChallengequestion, SecondChallengeAnswer, ThirdChallengeQuestion, ThirdChallengeAnswer, PositionID)
VALUES
(2000, 1000, 'ManagerMarc', 'M@rcmyw0rd', 100, 'Houston', 104, 'Maurice', 108, 'This one', 1000),
(2001, 1001, 'DCorell22', 'freneticBarge!', 102, 'Boston', 103, 'Maurice', 106, 'Clam Chowder', 1001),
(2002, 1002, 'MadMikey', 'asd!@#BLIMEY', 101, 'jaguar', 105, 'maiden china', 107, 'tenet', 1002);

INSERT INTO Categories
(CategoryID, CategoryName, CategoryDescription)
VALUES
(100, 'Skis', 'The best pairs of runners, designed for alpine, freestyle, or cross-country.'),
(101, 'Snowboards', 'Awesome boards for every condition: all-mountain, park, powder, or freeride.'),
(102, 'Ski Boots', 'The essential skiing footwear needed for comfort, power, and stability.'),
(103, 'Snowboard Boots', 'All kinds of board boots to fit all styles. From stiff to soft flex, and BOA to quick-pull laces.'),
(104, 'Ski Bindings', 'Get power transfer and safe releases with our variety of ski bindings.'),
(105, 'Snowboard Bindings', 'Our bindings give you power and control over your board as well as support for your ankles.'),
(106, 'Snow Sports Clothing', 'Insulated and snow-proof apparel to keep you warm and sharp on the mountain.'),
(107, 'Snow Sports Gear', 'The accessories you''ll need to stay frosty. Goggles, helmets, poles, and more.');

INSERT INTO Inventory
(InventoryID, ItemName, ItemDescription, CategoryID, RetailPrice, Cost, Quantity, RestockThreshold)
VALUES
(100, '2025 Atomic Bent 100 Skis', 'All-mountain freeride skis with a playful yet stable design for varied terrain.', 100, 649.95, 450, 25, 30),
(101, '2025 LINE Pandora 85 Skis', 'Lightweight women’s skis ideal for groomed runs and all-mountain exploration.', 100, 449.95, 360, 48, 30),
(102, '2025 Nordica Enforcer 94 Skis', 'Versatile and powerful skis with exceptional edge grip for intermediate to advanced skiers.', 100, 749.95, 525, 69, 30),
(103, '2024 K2 Reckoner 102 Skis', 'Freestyle skis offering a mix of stability and playfulness, ideal for park and all-mountain use.', 100, 599.95, 300, 41, 30),
(104, '2025 Salomon QST X Skis', 'High-performance all-mountain skis with enhanced floatation for powder and carving capability.', 100, 799.95, 560, 33, 30),

(105, '2025 Burton Custom X Snowboard', 'High-performance board designed for aggressive riders seeking precision and speed.', 101, 749.95, 525, 36, 30),
(106, 'K2 Alchemist Snowboard', 'Durable and responsive snowboard tailored for expert freeriders.', 101, 799.95, 560, 123, 30),
(107, '2024 Ride Warpig Snowboard', 'Compact and versatile, excelling in freestyle and all-mountain conditions.', 101, 499.95, 375, 149, 30),
(108, 'Jones Mountain Twin Snowboard', 'All-mountain board with a freestyle-oriented shape for playful yet controlled riding.', 101, 599.95, 420, 27, 30),
(109, '2025 Never Summer Proto FR Snowboard', 'Asymmetrical twin snowboard optimized for freestyle tricks and all-mountain carving.', 101, 619.95, 430, 111, 30),

(110, '2025 Salomon S Pro 120 GW Ski Boots', 'Comfortable, high-performance boots with precise power transmission.', 102, 599.95, 420, 31, 20),
(111, 'Atomic Hawx Prime 130 Ski Boots', 'Lightweight boots offering maximum power and a customizable fit for aggressive skiers.', 102, 699.95, 420, 71, 20),
(112, 'Tecnica Mach1 MV 120 Ski Boots', 'Versatile boots balancing performance and comfort for intermediate to advanced skiers.', 102, 649.99, 460, 34, 20),
(113, 'Dalbello Panterra 120 GW Ski Boots', 'Adjustable and forgiving boots for all-mountain versatility and comfort.', 102, 549.99, 400, 36, 20),
(114, 'Nordica Sportmachine 100 Ski Boots', 'Comfortable boots with medium flex, perfect for beginner to intermediate skiers.', 102, 399.95, 300, 93, 20),

(115, 'Burton Ion Snowboard Boots', 'High-performance boots for advanced riders seeking responsive support.', 103, 449.95, 340, 59, 20),
(116, 'Ride Lasso Pro Snowboard Boots', 'Dual Boa boots combining comfort and precision for all-mountain snowboarding.', 103, 349.95, 280, 35, 20),
(117, 'K2 Maysis Snowboard Boots', 'Durable and warm boots featuring an intuitive Boa lacing system for a custom fit.', 103, 369.95, 280, 75, 20),
(118, 'Salomon Dialogue Snowboard Boots', 'Flexible boots for freestyle and park riders who value comfort and versatility.', 103, 329.95, 250, 36, 20),
(119, 'ThirtyTwo Lashed Double Boa Snowboard Boots', 'Reliable boots with a dual Boa system for quick and secure adjustments.', 103, 359.95, 215, 38, 20),

(120, '2025 Marker Griffon 13 ID Ski Bindings', 'Versatile bindings compatible with various boot types, offering reliability and safety.', 104, 269.99, 200, 55, 20),
(121, 'Salomon Warden MNC 13 Ski Bindings', 'Multi-norm bindings providing exceptional power transmission and adaptability.', 104, 249.99, 180, 72, 20),
(122, 'Look Pivot 15 GW Ski Ski Bindings', 'Durable bindings with precise release mechanisms for expert skiers.', 104, 399.95, 300, 22, 20),
(123, 'Atomic Shift MNC 13 Ski Bindings', 'Lightweight touring bindings with downhill capability and boot versatility.', 104, 599.95, 420, 92, 20),
(124, 'Tyrolia Attack 14 GW Ski Bindings', 'Compact, high-performance bindings suitable for all-mountain skiing.', 104, 229.95, 175, 56, 20),

(125, 'Union Atlas Snowboard Bindings', 'Designed for intermediate to advanced riders, these bindings offer firm flex and a lightweight nylon baseplate with aluminum heelcups for durability and responsiveness.', 105, 369.95, 260, 47, 20),
(126, 'Burton Step On Women’s Snowboard Bindings', 'Featuring the Step On system for quick and secure boot entry, these bindings combine all-mountain performance with unmatched convenience.', 105, 299.95, 200, 27, 20),
(127, 'Jones Mercury Snowboard Bindings', 'Built for all-mountain versatility, these bindings have a medium-stiff flex and advanced dampening to balance control and comfort on any terrain.', 105, 349.95, 250, 24, 20),

(128, 'Arc''teryx Sabre LT Jacket', 'Lightweight, weatherproof jacket designed for backcountry skiing and snowboarding.', 106, 699, 490, 25, 15),
(129, 'The North Face Thermoball Eco Jacket', 'Insulated, packable jacket offering eco-friendly warmth in cold conditions.', 106, 230, 180, 27, 15),
(130, 'Patagonia PowSlayer Bib Pants', 'Durable, waterproof pants with excellent breathability for serious skiers and snowboarders.', 106, 699.99, 400, 39, 15),

(131, 'Smith I/O MAG Goggles', 'Premium goggles featuring interchangeable lenses for clear vision in changing light conditions.', 107, 280, 210, 33, 30),
(132, 'Black Diamond Traverse Ski Poles', 'Lightweight and adjustable poles perfect for skiing or snowshoeing.', 107, 99.95, 75, 26, 20),
(133, 'Dakine Heli Pro 20L Backpack', 'Compact, feature-rich backpack with storage for avalanche gear and hydration systems.', 107, 120, 90, 20, 10);

INSERT INTO Discounts
(DiscountID, DiscountCode, Description, DiscountLevel, InventoryID, DiscountType, DiscountPercentage, DiscountDollarAmount, ExpirationDate)
VALUES
(3000, 'WELCOME', '10% off entire purchase for new customers.', 0, null, 0, 0.1, null, '2025-03-10'),
(3001, 'BURTONBOON', '$100 off the 2025 Burton Custom X Snowboard.', 1, 105, 1, null, 100, '2025-02-28');

INSERT INTO Orders
(OrderID, PersonID, OrderDate, CC_Number, ExpDate, CCV)
VALUES
(1000, 1009, '2024-12-05', '1231-2312-3123-1231', '12/25', '123');

INSERT INTO OrderDetails
(OrderDetailsID, OrderID, InventoryID, Quantity)
VALUES
(1, 1000, 100, 2),
(2, 1000, 100, 2),
(3, 1000, 102, 3),
(4, 1000, 100, 2),
(5, 1000, 102, 3),
(6, 1000, 109, 4);