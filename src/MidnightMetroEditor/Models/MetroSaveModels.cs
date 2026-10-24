
// AUTO-SYNCED from Midnight Metro SaveModels.cs
namespace MidnightMetroEditor.Models
{
    public class MetroSaveFile
    {
        public int version = 3;
        public string savedUtc;
        public MetroSaveSession session = new();
        public MetroSaveGrid grid = new();
        public MetroSaveResidents residents = new();
        /// <summary>Archived deceased — lineage / widowed spouse lookups (v22+).</summary>
        public MetroSaveResidents deceased = new();
        /// <summary>Sparse underground metro cells (v18+).</summary>
        public MetroSaveSubway subway = new();
        /// <summary>News feed archive (v31+).</summary>
        public MetroSaveNews news = new();
        /// <summary>Named metro corridors (v31+).</summary>
        public MetroSaveMetroLines metroLines = new();
        /// <summary>Bus/tram lines, stops, one-ways, and overpass decks (v74+).</summary>
        public MetroSaveSurfaceTransit surfaceTransit = new();
        /// <summary>Station rental bikes + citizen vehicle state (v32+).</summary>
        public MetroSaveMobility mobility = new();
        /// <summary>Mayor / council election calendar (v38+).</summary>
        public MetroSaveElections elections = new();
        /// <summary>Prosecution cases (v43+).</summary>
        public MetroSaveJustice justice = new();
        /// <summary>Gang organizations (v47+).</summary>
        public MetroSaveGangs gangs = new();
        /// <summary>Per-citizen criminal ledger rows (v47+).</summary>
        public MetroSaveCriminalLedger criminalLedger = new();
        /// <summary>Licensed vs illegal vice lots (v51+); superseded by <see cref="workplaces"/> vice fields (v55+).</summary>
        public MetroSaveNightlife nightlife = new();
        /// <summary>Named gang chunk ownership (v51+).</summary>
        public MetroSaveGangTurf gangTurf = new();
        /// <summary>Lot + household workplaces — jobs, fulfillment, vice (v55+).</summary>
        public MetroSaveWorkplaces workplaces = new();
        /// <summary>Bank institutions + customer accounts (v76+).</summary>
        public MetroSaveBank bank = new();
    }

    public class MetroSaveBank
    {
        public int nextInstitutionId = 1;
        public int nextAccountId = 1;
        public int treasuryAccountId = -1;
        public int[]? institutionId;
        public int[]? institutionExternal;
        public int[]? institutionX;
        public int[]? institutionY;
        public string[]? institutionName;
        public float[]? institutionFirmBalance;
        public int[]? accountId;
        public int[]? accountOwnerKind;
        public int[]? accountX;
        public int[]? accountY;
        public int[]? accountInstitutionId;
        public float[]? accountBalance;
        /// <summary>Criminal account owner: citizen rosterId, or -gangId (v77+).</summary>
        public int[]? accountOwnerRosterId;
    }

    public class MetroSaveMobility
    {
        public int fleetSize;
        public int bikesInTransit;
        public int[]? rentalStationX;
        public int[]? rentalStationY;
        public int[]? rentalStationBikes;
    }
    public class MetroSaveSubway
    {
        public int[]? x;
        public int[]? y;
        public int[]? kind;
        /// <summary>Straight tunnel link endpoints (v19+).</summary>
        public int[]? linkAx;
        public int[]? linkAy;
        public int[]? linkBx;
        public int[]? linkBy;
        /// <summary>Multi-depth stations and link metadata (v20+).</summary>
        public int[]? stationDepthFlat;
        public int[]? linkADepth;
        public int[]? linkBDepth;
        public int[]? linkKind;
    }
    public class MetroSaveSession
{
    public const int DefaultStartingTreasury = 500_000;
        public int day = 1;
        public string cityName = "Midnight Metro";
        public int randomSeed = 12345;
        public int treasury = MetroSaveSession.DefaultStartingTreasury;
        /// <summary>Local calendar date when the city was founded; sim day 1.</summary>
        public int creationYear;
        public int creationMonth;
        public int creationDay;
        /// <summary>Auto growth toggles (v10+).</summary>
        public int autoZoneFromDemand = 1;
        public int autoGrowResidential = 1;
        public int autoGrowCommercial = 1;
        public int autoGrowMixed = 1;
        public int autoGrowOffice = 1;
        public int autoGrowIndustrial = 1;
        /// <summary>Auto-place utility/service buildings when demand prompts fire (v28+).</summary>
        public int autoPlaceUtilities = 1;
        /// <summary>Auto-place police academy/station when crime prompts fire (v30+).</summary>
        public int autoPlacePolice = 1;
        /// <summary>Auto-mode economy repair (v75+).</summary>
        public int autoEconomyRepair = 1;
        public int showPurchasableBlocks = 1;
        /// <summary>1 when written by auto-save (v11+).</summary>
        public int isAutoSave;
        /// <summary>World coordinates for regional ethnicity (v16+).</summary>
        public float latitude;
        public float longitude;
        /// <summary>Linked crime + police bundle tier 0–4 (v29+).</summary>
        public int crimeProgressionTier;
        /// <summary>Sim day when B1 street bundle was declined; 0 = never (v29+).</summary>
        public int streetCrimeBundleDeclinedDay;
        /// <summary>1 after save editor / repair cleared metro — planner expands for a few days (v39+).</summary>
        public int metroNetworkResetPending;
        /// <summary>Highway link cell for regional state prison (v42+); -1 when unset.</summary>
        public int regionalPrisonLinkX = -1;
        public int regionalPrisonLinkY = -1;
        /// <summary>Federal task-force contract active (v42+).</summary>
        public int federalPoliceContractActive;
        public int federalPoliceContractSignedDay;
        public int federalPoliceContractDaysRemaining;
        /// <summary>Bitmask of regional police/justice service contracts (v60+).</summary>
        public int externalCrimeServiceMask;
        /// <summary>Spendable progress-tree tokens (v61+).</summary>
        public int progressTokens;
        /// <summary>Spendable crime-path progress tokens (v67+).</summary>
        public int crimeProgressTokens;
        /// <summary>Bitmask of city tiers that already granted tokens (v61+).</summary>
        public int progressTokenGrantsMask;
        /// <summary>Deferred milestone free land while owned lots remain (v73+).</summary>
        public int pendingFreeLandChunks;
        /// <summary>Civic unlock tree tier 0–4 (v62+; remapped v68).</summary>
        public int civicProgressionTier;
        /// <summary>Utility unlock tree tier 0–4 (v68+).</summary>
        public int utilityProgressionTier;
        /// <summary>Transport unlock tree tier 0–5 (v63+).</summary>
        public int transportProgressionTier;
        /// <summary>Purchased road hierarchy 0–4 (v72+): None/Local/Collector/Arterial/Highway.</summary>
        public int roadHierarchyUnlock;
        /// <summary>Lifetime local power generation in MW·days (v64+).</summary>
        public float lifetimePowerMwDays;
        /// <summary>Which power MW·day thresholds already granted a token (v64+).</summary>
        public int progressPowerTokenMask;
        /// <summary>Lifetime local water supply unit·days (v67+).</summary>
        public float lifetimeWaterSupplyDays;
        /// <summary>Which water unit·day thresholds already granted a token (v67+).</summary>
        public int progressWaterTokenMask;
        /// <summary>Lifetime school graduates for token earn (v64+).</summary>
        public int lifetimeGraduates;
        /// <summary>Lifetime school dropouts for token earn (v64+).</summary>
        public int lifetimeDropouts;
        /// <summary>Graduate-token steps already paid (v64+).</summary>
        public int progressGraduateTokenSteps;
        /// <summary>Dropout-token steps already paid (v64+).</summary>
        public int progressDropoutTokenSteps;
        public int lifetimeMailDelivered;
        public int progressMailTokenSteps;
        public int lifetimeGarbageCollected;
        public int progressGarbageCollectTokenSteps;
        public int lifetimeGarbageProcessed;
        public int progressGarbageProcessTokenSteps;
        public int lifetimeMetroRiders;
        public int progressMetroRiderTokenSteps;
        public int progressRidersPerLineTokenMask;
        public int lifetimeArrests;
        public int progressArrestTokenSteps;
        public int lifetimeConvictions;
        public int progressConvictionTokenSteps;
        public int lifetimeUnsolvedCrimes;
        public int progressUnsolvedCrimeTokenSteps;
        public int lifetimeViceLotDays;
        public int progressViceLotDayTokenSteps;
        public int lifetimeBrothelCustomers;
        public int progressBrothelCustomerTokenSteps;
        public int transportProgressTokens;
        public int utilityProgressTokens;
        public int civicProgressTokens;
        /// <summary>Time of day when saved (0–24, v44+).</summary>
        public float simHour;
        /// <summary>Sim speed preset when saved (v71+): 0 Normal, 1 Fast, 2 Faster, 3 Paused.</summary>
        public int speedPreset = 3;
        /// <summary>Weather kind enum (v71+).</summary>
        public int weatherKind;
        /// <summary>Air temperature °C (v71+).</summary>
        public float temperatureC = 15f;
        /// <summary>Lots per purchasable block (v71+); 16 new, 8/7 legacy.</summary>
        public int worldMapLotSize = 16;
        /// <summary>Blocks along one axis for this save (v71+); 32 new.</summary>
        public int worldMapBlocksAxis = 32;
        /// <summary>Street network style enum (v76+): Grid / EuOrganic / FreeForm.</summary>
        public int streetNetworkStyle = 1;
        /// <summary>Lots between streets / block depth (v76+).</summary>
        public int streetBlockDepth = 6;
        /// <summary>City macro layout kind enum (v76+).</summary>
        public int cityLayoutKind;
        /// <summary>1 when tax rate fields were written (v76+).</summary>
        public int taxRatesSaved;
        /// <summary>Daily account levy rate 0–1 (v76+).</summary>
        public float taxAccountLevyRate = 0.02f;
        /// <summary>VAT rates 0–1 by goods type (v76+).</summary>
        public float taxVatIndustry = 0.08f;
        public float taxVatCommercial = 0.12f;
        public float taxVatOffice = 0.10f;
        public float taxVatConstruction = 0.05f;
        /// <summary>1 when map camera pose was written (v66+).</summary>
        public int mapCameraSaved;
        public float mapCameraX;
        public float mapCameraY;
        public float mapCameraZ;
        public float mapCameraPitch;
        public float mapCameraYaw;
    }
    public class MetroSaveGrid
    {
        public int width;
        public int height;
        public int[]? type;
        public int[]? population;
        public int[]? wealth;
        public int[]? ownerRosterId;
        /// <summary>1 = unlocked land block, 0 = locked (v5+).</summary>
        public int[]? chunkUnlocked;
        /// <summary>Per-cell zone enum value (v6+).</summary>
        public int[]? zone;
        /// <summary>Lot footprint + floors (v7+).</summary>
        public int[]? lotWidth;
        public int[]? lotHeight;
        public int[]? lotAnchorX;
        public int[]? lotAnchorY;
        public int[]? maxFloors;
        public int[]? builtFloors;
        public string[]? buildingItemId;
        /// <summary>Rooftop workshop attachments (v9+).</summary>
        public string[]? rooftopItemId;
        /// <summary>Ground-floor civic/police embed CellType on commercial hosts (v65+).</summary>
        public int[]? embeddedCivicType;
        /// <summary>Street class, lanes, lights (v8+).</summary>
        public int[]? streetRoadClass;
        public int[]? streetRoadLanes;
        public int[]? streetLights;
        /// <summary>0–1000 scaled pollution + density tier (v12+).</summary>
        public int[]? groundPollution;
        public int[]? airPollution;
        public int[]? noisePollution;
        public int[]? densityTier;
        /// <summary>Construction state (v13+).</summary>
        public int[]? constructionCompleteDay;
        public int[]? constructionKind;
        public int[]? pendingType;
        public int[]? pendingMaxFloors;
        public int[]? pendingBuiltFloors;
        public int[]? pendingPopulation;
        public int[]? pendingWealth;
        public int[]? pendingDensityTier;
        public int[]? pendingLotWidth;
        public int[]? pendingLotHeight;
        public string[]? pendingBuildingItemId;
        public int[]? mixedUpperUse;
        /// <summary>Construction animation start snapshot (v15+).</summary>
        public int[]? constructionStartDay;
        public int[]? constructionStartLotWidth;
        public int[]? constructionStartLotHeight;
        public int[]? constructionStartBuiltFloors;
        /// <summary>Workplace staffing and supply chain (v26+).</summary>
        public int[]? jobSlotTarget;
        public int[]? vacancyStreakDays;
        public int[]? supplyFulfillment;
        public int[]? customerFulfillment;
        /// <summary>Uncollected refuse 0–1000 scaled (v28+).</summary>
        public int[]? garbageBacklog;
        /// <summary>Backed-up sewer 0–500 scaled (v28+).</summary>
        public int[]? sewageBacklog;
        /// <summary>Garbage truck visit strength 0–255 (v28+).</summary>
        public int[]? garbageCollectionLevel;
        /// <summary>Mail van visit strength 0–255 (v28+).</summary>
        public int[]? postalDeliveryLevel;
        /// <summary>Street utility carrier flags per cell (v28+).</summary>
        public int[]? streetUtilityNetworks;
        /// <summary>World-map lot kind / road subtype / grade (v71+).</summary>
        public int[]? lotKind;
        public int[]? roadSubtype;
        public int[]? wayGrade;
        public int[]? headingDeg;
        public int[]? roadHalfMask;
        public int[]? trackSubtype;
        public int[]? speedLimitKmh;
        /// <summary>Terrain biome / elevation / water plane (v72+).</summary>
        public int[]? terrainKind;
        public int[]? elevation;
        public int[]? waterLevel;
    }
    public class MetroSaveResidents
    {
        public int[]? rosterId;
        public int[]? givenNameId;
        public int[]? familyNameId;
        public int[]? appearanceSex;
        public int[]? appearanceEthnicity;
        public int[]? homeX;
        public int[]? homeY;
        public int[]? workplaceX;
        public int[]? workplaceY;
        public int[]? job;
        public int[]? traitIntelligence;
        public int[]? traitHealth;
        public int[]? traitAggression;
        /// <summary>Founder DNA hex (v16+).</summary>
        public string[]? geneticDna;
        /// <summary>Age in years (v17+).</summary>
        public float[]? ageYears;
        /// <summary>1 = retired from workforce (v17+).</summary>
        public int[]? isRetired;
        /// <summary>Family & education (v21+).</summary>
        public int[]? spouseRosterId;
        public int[]? partnerRosterId;
        public int[]? partnerBondDays;
        public int[]? parent1RosterId;
        public int[]? parent2RosterId;
        public int[]? isPregnant;
        public int[]? pregnancyDaysRemaining;
        public int[]? pregnancyFatherRosterId;
        public int[]? pregnancyOutOfWedlock;
        public int[]? pregnancyFetusCount;
        public int[]? pregnancyContext;
        /// <summary>Intraday labor schedule (v53+).</summary>
        public int[]? pregnancyDueDay;
        public float[]? pregnancyDueHour;
        public int[]? pregnancyBirthsPending;
        public float[]? pregnancyNextBirthHour;
        public int[]? reproductiveCycleDay;
        public int[]? educationLevel;
        public float[]? educationYears;
        public int[]? religionId;
        /// <summary>First intercourse age (v23+, adult-content saves only).</summary>
        public float[]? virginityLostAgeYears;
        /// <summary>School enrollment & family schedule (v24+).</summary>
        public int[]? schoolX;
        public int[]? schoolY;
        public int[]? exSpouseRosterId;
        public int[]? custodyDaysMask;
        public int[]? workAbsencesThisWeek;
        public int[]? employmentWarnings;
        /// <summary>School enrollment, daycare, unemployment (v25+).</summary>
        public int[]? unemployedDays;
        public int[]? daycareX;
        public int[]? daycareY;
        public int[]? attendanceWeekIndex;
        /// <summary>Cause of death for archived residents (v27+).</summary>
        public int[]? deathCause;
        /// <summary><see cref="CitizenSchoolPlacement"/> per resident (v29+).</summary>
        public int[]? schoolPlacement;
        /// <summary>Stay-home parent roster id when placement is StayHomeParent (v29+).</summary>
        public int[]? stayHomeParentRosterId;
        /// <summary>Personal mobility assets (v32+).</summary>
        public int[]? ownsCar;
        public int[]? ownsPersonalBike;
        public int[]? carStolen;
        public int[]? bikeStolen;
        public int[]? carParkedX;
        public int[]? carParkedY;
        public int[]? personalBikeParkedX;
        public int[]? personalBikeParkedY;
        /// <summary><see cref="CitizenBirthOrigin"/> per resident (v36+).</summary>
        public int[]? birthOrigin;
        /// <summary><see cref="CitizenConceptionKind"/> per resident (v40+).</summary>
        public int[]? conceptionKind;
        /// <summary>Crime dossier fields (v37+).</summary>
        public int[]? criminalRecord;
        public int[]? boloActive;
        public int[]? boloIssuedDay;
        public int[]? boloCrimeKind;
        public int[]? boloLotX;
        public int[]? boloLotY;
        public int[]? boloNewsArticleId;
        public int[]? warrantActive;
        public int[]? warrantIssuedDay;
        public int[]? warrantCrimeKind;
        public int[]? warrantLotX;
        public int[]? warrantLotY;
        public int[]? stationDetained;
        public int[]? stationDetainReleaseDay;
        public float[]? stationDetainReleaseHour;
        public int[]? stationDetainLotX;
        public int[]? stationDetainLotY;
        public int[]? stationDetainChargeKind;
        /// <summary>Adult vs juvenile conviction counters (v38+).</summary>
        public int[]? adultConvictionCount;
        public int[]? juvenileConvictionCount;
        /// <summary>Jail sentence end day + active case link (v43+).</summary>
        public int[]? incarceratedUntilDay;
        public int[]? activeJusticeCaseId;
        /// <summary>Police academy cadet / patrol rank (v45+).</summary>
        public int[]? policeRank;
        public int[]? policeTrainingDays;
        /// <summary>Role slot at workplace + job-market eligibility (v46+).</summary>
        public int[]? workSlotIndex;
        public int[]? workSubwaySlot;
        public int[]? jobEligibleDay;
        /// <summary>Gang membership + youth spiral (v47+).</summary>
        public int[]? gangId;
        public int[]? gangRole;
        public int[]? youthCrimeExposure;
        public int[]? isSchoolDropout;
        /// <summary>Imported civic staff — wages exempt from city wage-tax income (v69+).</summary>
        public int[]? wageTaxExempt;
        /// <summary>Per-citizen happiness 0–100 (v75+).</summary>
        public int[]? happiness;
        /// <summary>Academy credential status (v69+).</summary>
        public int[]? academyStatus;
        /// <summary>Soldier/member rank 1–10 within crew role (v48+).</summary>
        public int[]? gangLevel;
        /// <summary>Turned official — crew payoff/blackmail, not membership (v49+).</summary>
        public int[]? compromisedByGangId;
        public int[]? compromiseKind;
        public int[]? compromiseDay;
        /// <summary>Active kidnap captivity (v74+).</summary>
        public int[]? kidnapGangId;
        public int[]? kidnapDay;
        public int[]? kidnapWasPublicTrust;
        /// <summary>Affiliate vs member + initiation + solo serial (v50+).</summary>
        public int[]? gangStanding;
        public int[]? gangInitiationDays;
        public int[]? serialHiddenCrimes;
        /// <summary>Sim day resident arrived; 0 = legacy long-term (v52+).</summary>
        public int[]? residentSinceDay;
        /// <summary>Bound <see cref="MetroWorkplace"/> id (v55+).</summary>
        public int[]? workplaceId;
    }
    public class MetroSaveGangs
    {
        public int nextGangId = 1;
        public int[]? gangId;
        public int[]? nameId;
        public int[]? hqX;
        public int[]? hqY;
        public int[]? bossRosterId;
        public int[]? notoriety;
        public int[]? membersRecruited;
        /// <summary>Crew activity + border rivalry (v51+).</summary>
        public int[]? activity;
        public int[]? rivalGangId;
        public int[]? rivalryScore;
    }
    public class MetroSaveNightlife
    {
        public int[]? lotX;
        public int[]? lotY;
        public int[]? viceKind;
        public int[]? ownerGangId;
    }
    public class MetroSaveGangTurf
    {
        public int[]? chunkIndex;
        public int[]? gangId;
    }
    public class MetroSaveWorkplaces
    {
        public int[]? workplaceId;
        public int[]? anchorX;
        public int[]? anchorY;
        public int[]? siteKind;
        public int[]? category;
        public int[]? hostRosterId;
        public int[]? jobSlotTarget;
        public int[]? vacancyStreakDays;
        public int[]? supplyFulfillment;
        public int[]? customerFulfillment;
        public int[]? viceKind;
        public int[]? ownerGangId;
        public int[]? wealth;
    }
    public class MetroSaveCriminalLedger
    {
        public int[]? rosterId;
        public int[]? day;
        public int[]? crimeKind;
        public int[]? proven;
        public int[]? gangId;
        public int[]? weight;
    }
    public class MetroSaveJustice
    {
        public int nextCaseId = 1;
        public MetroSaveJusticeCaseRow[] cases;
    }
    public class MetroSaveJusticeCaseRow
    {
        public int caseId;
        public int offenderRosterId;
        public int victimRosterId;
        public int crimeKind;
        public int incidentX;
        public int incidentY;
        public int stage;
        public int evidenceScore;
        public int openedDay;
        public int stageDay;
        public int trialDay;
        public int incarceratedUntilDay;
        public int fineAmount;
        public int assignedJudgeRosterId;
        public int verdict;
        public int sentenceDays;
        public int mistrialCount;
        public int pleaCooperating;
    }
    public class MetroSaveMayorHonorRow
    {
        public int rosterId;
        public int termStartDay;
        public int termEndDay;
        public int consecutiveTerms;
        /// <summary>1 when seated by interim appointment, not election.</summary>
        public int interim;
    }
    public class MetroSaveElections
    {
        public int cycleAnchorDay;
        public int nextMayorElectionDay;
        public int nextCouncilElectionDay;
        public int mayorTermStartDay;
        public int mayorConsecutiveTerms;
        public int mayorRosterId;
        public int mayorInterim;
        public int activeRace;
        public int campaignStartDay;
        public int electionDay;
        public int specialElection;
        public int[]? mayorCandidates;
        public int[]? mayorVotePermille;
        public int[]? councilSlateMembers;
        public int[]? councilSlateVotePermille;
        public int councilSlateSize;
        public MetroSaveMayorHonorRow[] mayorHonor;
        /// <summary>Police chief + DA appointments (v51+).</summary>
        public int policeChiefRosterId;
        public int districtAttorneyRosterId;
        public int policeChiefAppointedDay;
        public int districtAttorneyAppointedDay;
        /// <summary>Spread ballot + morning/evening poll snapshots (v52+).</summary>
        public int[]? mayorBallotTotals;
        public int[]? councilBallotTotals;
        public int ballotVotersCollected;
        public int[]? pollMayorPermille;
        public int[]? pollCouncilPermille;
        /// <summary>Last poll slot index for morning/evening polls (v57+).</summary>
        public int lastPollSlot;
    }
    public class MetroSaveNewsArticleRow
    {
        public int id;
        public int day;
        public float hour;
        public int category;
        public string outlet;
        public string headline;
        public string subhead;
        public string body;
        public int lotX = -1;
        public int lotY;
        public int subjectRosterId;
        public int victimRosterId;
        public int crimeKind;
        public float crimePressurePercent;
        public int readFlag;
        public int boloFlag;
        public int metroLineId;
        public int metroStationsCount;
        public int metroTunnelCells;
        public int metroLinesOpened;
    }
    public class MetroSaveNews
    {
        public int nextId;
        public int lastDailyBriefingDay = -1;
        public MetroSaveNewsArticleRow[]? articles;
    }
    public class MetroSaveMetroLineRow
    {
        public int lineId;
        public string displayName;
        public string namingPackId;
        public int colorIndex;
        public int capacity;
        public int schedule;
        public int visibleOnMap = 1;
        public string namingStyleId;
        public int transportKind;
    }
    public class MetroSaveMetroStationRow
    {
        public int x;
        public int y;
        public int depth;
        public int enabled;
    }
    public class MetroSaveMetroLineLinkRow
    {
        public int lineId;
        public int ax;
        public int ay;
        public int ad;
        public int bx;
        public int by;
        public int bd;
    }
    public class MetroSaveMetroLineRidershipRow
    {
        public int lineId;
        public float dailyRiders;
        public float pulseRiders;
    }
    public class MetroSaveMetroLines
    {
        public int nextLineId = 1;
        public string cityNamingPackId;
        public string cityNamingStyleId;
        public MetroSaveMetroLineRow[]? lines;
        public MetroSaveMetroLineLinkRow[]? linkOwners;
        public MetroSaveMetroStationRow[]? stations;
        /// <summary>Stations/tunnels under construction (v33+).</summary>
        public MetroSaveSubwayBuildRow[]? buildJobs;
        /// <summary>Intraday metro ridership totals (v35+).</summary>
        public int dailyRiders;
        public int pulseRiders;
        public MetroSaveMetroLineRidershipRow[]? ridershipByLine;
    }
    public class MetroSaveSubwayBuildRow
    {
        public int kind;
        public int ax;
        public int ay;
        public int ad;
        public int bx;
        public int by;
        public int bd;
        public int startDay;
        public int completeDay;
        public int tunnelSpanCells;
    }
    public class MetroSaveSurfaceStopRow
    {
        public int id;
        public int x;
        public int y;
        public int mode;
        public int kind;
        public int lineId;
        public float waiting;
        public int visitsToday;
    }
    public class MetroSaveSurfaceLineRow
    {
        public int id;
        public string name;
        public int kind;
        public int colorIndex;
        public float boardingsToday;
        public int[]? stopIds;
    }
    public class MetroSaveRoadFlowRow
    {
        public int x;
        public int y;
        public int vehicleBearing;
        public int overpassAxis;
    }
    public class MetroSaveSurfaceTransit
    {
        public int nextStopId = 1;
        public int nextLineId = 1;
        public MetroSaveSurfaceStopRow[]? stops;
        public MetroSaveSurfaceLineRow[]? lines;
        public MetroSaveRoadFlowRow[]? roadFlow;
    }
}
