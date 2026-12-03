namespace Dynamic914
{
    internal static class DefaultConfig
    {
        internal const string DEFAULT_CONFIG = @"{
	""recipes"" :
	[
		{
			""type"" : ""item"",
			""value"" : ""Coin"",
			""rough"" : [ {""type"" : ""item"", ""value"" : ""None"", ""rolls"" : 1} ],
			""coarse"" : [ {""type"" : ""item"", ""value"" : ""Coin"", ""rolls"" : 1} ],
			""oneone"" :
			[
				{""type"" : ""item"", ""value"" : ""Coin"", ""rolls"" : 2},
				{""type"" : ""items"", ""value"" : [""Coin"", ""Coin""], ""rolls"" : 1}
			],
			""fine"" :
			[
				{""type"" : ""items"", ""value"" : [""Coin"", ""Coin""], ""rolls"" : 1},
				{""type"" : ""items"", ""value"" : [""Coin"", ""Coin"", ""Coin""], ""rolls"" : 1},
				{""type"" : ""item"", ""value"" : ""KeycardJanitor"", ""rolls"" : 4},
				{""type"" : ""ammo"", ""value"" : {""type"" : ""Ammo9x19"", ""amount"" : 1}, ""rolls"" : 2}
			],
			""veryfine"" :
			[
				{""type"" : ""item"", ""value"" : ""None"", ""rolls"": 8},
				{""type"" : ""items"", ""value"" : [""Coin"", ""Coin"", ""Coin""], ""rolls"": 1},
				{""type"" : ""items"", ""value"" : [""Coin"", ""Coin"", ""Coin"", ""Coin"", ""Coin""], ""rolls"": 1},
				{""type"" : ""item"", ""value"" : ""KeycardJanitor"", ""rolls"": 2},
				{""type"" : ""item"", ""value"" : ""KeycardScientist"", ""rolls"": 4},
				{""type"" : ""ammo"", ""value"" : {""type"" : ""Ammo9x19"", ""amount"" : 3}, ""rolls"" : 2},
				{""type"" : ""ammo"", ""value"" : {""type"" : ""Ammo556x45"", ""amount"" : 1}, ""rolls"" : 1},
				{""type"" : ""ammo"", ""value"" : {""type"" : ""Ammo44cal"", ""amount"" : 1}, ""rolls"" : 1}
			]
		},
		{
			""type"" : ""item"" ,
			""value"" : ""Flashlight"",
			""rough"" : [ {""type"" : ""item"", ""value"" : ""None"", ""rolls"" : 1}, {""type"" : ""item"", ""value"" : ""Coin"", ""rolls"" : 1} ],
			""coarse"" : [ {""type"" : ""items"", ""value"" : [""Coin"", ""Coin""], ""rolls"" : 1} ],
			""oneone"" :
			[
				{""type"" : ""items"", ""value"" : [""Coin"", ""Coin"", ""Coin""], ""rolls"" : 1},
				{""type"" : ""item"", ""value"" : ""Radio"", ""rolls"" : 1},
			],
			""fine"" :
			[
				{""type"" : ""item"", ""value"" : ""GrenadeFlash"", ""rolls"" : 1},
			],
			""veryfine"" :
			[
				{""type"" : ""item"", ""value"" : ""None"", ""rolls"" : 3},
				{""type"" : ""item"", ""value"" : ""GrenadeFlash"", ""rolls"" : 1},
				{""type"" : ""item"", ""value"" : ""Radio"", ""rolls"" : 1},
				{""type"" : ""items"", ""value"" : [""GrenadeFlash"", ""GunCOM15"", ""Ammo9x19""], ""rolls"" : 1},
			]
		},
		{
			""type"" : ""candy"",
			""value"" : ""Black"",
			""rough"" : [ {""type"" : ""candy"", ""value"" : ""Brown"", ""rolls"" : 1} ],
			""coarse"" : [ {""type"" : ""candy"", ""value"" : ""Brown"", ""rolls"" : 1} ],
			""oneone"" : [ {""type"" : ""candy"", ""value"" : ""Black"", ""rolls"" : 1} ],
			""fine"" : [ {""type"" : ""candy"", ""value"" : ""Pink"", ""rolls"" : 1} ],
			""veryfine"" : [ {""type"" : ""candy"", ""value"" : ""Pink"", ""rolls"" : 1} ]
		}
	]
}";
    }
}