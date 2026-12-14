// Auto-generated list of Roblox enums.
// Updated as of 0.751.0.7511587
using System;

namespace RobloxFiles.Enums
{
    public enum AccessModifierType
    {
        Allow,
        Deny,
    }

    public enum AccessoryType
    {
        Unknown,
        Hat,
        Hair,
        Face,
        Neck,
        Shoulder,
        Front,
        Back,
        Waist,
        TShirt,
        Shirt,
        Pants,
        Jacket,
        Sweater,
        Shorts,
        LeftShoe,
        RightShoe,
        DressSkirt,
        Eyebrow,
        Eyelash,
    }

    public enum AccountLinkAvailability
    {
        Available,
        DeviceIneligible,
        PlayerIneligible,
    }

    public enum ActionType
    {
        Nothing,
        Pause,
        Lose,
        Draw,
        Win,
    }

    public enum ActivePayerStatus
    {
        Unknown,
        Never,
        Lapsed,
        Casual50Percent,
        Intermediate35Percent,
        Top15Percent,
    }

    public enum ActuatorRelativeTo
    {
        Attachment0,
        Attachment1,
        World,
    }

    public enum ActuatorType
    {
        None,
        Motor,
        Servo,
    }

    public enum AdAvailabilityResult
    {
        IsAvailable = 1,
        DeviceIneligible,
        ExperienceIneligible,
        InternalError,
        NoFill,
        PlayerIneligible,
        PublisherIneligible,
    }

    public enum AdEventType
    {
        VideoLoaded,
        VideoRemoved,
        UserCompletedVideo,
        RewardedAdLoaded,
        RewardedAdGrant,
        RewardedAdUnloaded,
    }

    public enum AdFormat
    {
        RewardedVideo,
    }

    public enum AdShape
    {
        HorizontalRectangle = 1,
    }

    public enum AdTeleportMethod
    {
        Undefined,
        PortalForward,
        InGameMenuBackButton,
        UIBackButton,
    }

    public enum AdUIEventType
    {
        AdLabelClicked,
        VolumeButtonClicked,
        FullscreenButtonClicked,
        PlayButtonClicked,
        PauseButtonClicked,
        CloseButtonClicked,
        WhyThisAdClicked,
        PlayEventTriggered,
        PauseEventTriggered,
    }

    public enum AdUIType
    {
        None,
        Image,
        Video,
    }

    public enum AdUnitStatus
    {
        Inactive,
        Active,
    }

    public enum AdornCullingMode
    {
        Automatic,
        Never,
    }

    public enum AdornShading
    {
        Default,
        Shaded,
        XRay,
        XRayShaded,
        AlwaysOnTop,
    }

    public enum AgeCheckStatus
    {
        Unchecked,
        Checked,
    }

    public enum AlignType
    {
        Parallel,
        Perpendicular,
        PrimaryAxisParallel,
        PrimaryAxisPerpendicular,
        PrimaryAxisLookAt,
        AllAxes,
    }

    public enum AlphaMode
    {
        Overlay,
        Transparency,
        TintMask,
        Opaque,
    }

    public enum AnalyticsCustomFieldKeys
    {
        CustomField01,
        CustomField02,
        CustomField03,
    }

    public enum AnalyticsEconomyAction
    {
        Default,
        Acquire,
        Spend,
    }

    public enum AnalyticsEconomyFlowType
    {
        Sink,
        Source,
    }

    public enum AnalyticsEconomyTransactionType
    {
        IAP,
        Shop,
        Gameplay,
        ContextualPurchase,
        TimedReward,
        Onboarding,
    }

    public enum AnalyticsLogLevel
    {
        Trace,
        Debug,
        Information,
        Warning,
        Error,
        Fatal,
    }

    public enum AnalyticsProgressionStatus
    {
        Default,
        Begin,
        Complete,
        Abandon,
        Fail,
    }

    public enum AnalyticsProgressionType
    {
        Custom,
        Start,
        Fail,
        Complete,
    }

    public enum AnimatedImageScaleType
    {
        Stretch,
        Tile,
        Fit,
        Crop,
    }

    public enum AnimationClipFromVideoStatus
    {
        Initializing,
        Pending,
        Processing,
        ErrorGeneric = 4,
        Success = 6,
        ErrorVideoTooLong,
        ErrorNoPersonDetected,
        ErrorVideoUnstable,
        Timeout,
        Cancelled,
        ErrorMultiplePeople,
        ErrorUploadingVideo = 2001,
    }

    public enum AnimationNodeBlend2DInputMode
    {
        Cartesian,
        Polar,
    }

    public enum AnimationNodeBlendMode
    {
        Over,
        Add,
        Subtract,
    }

    public enum AnimationNodeInterruptible
    {
        Always,
        Finished,
        Trigger,
    }

    public enum AnimationNodePhaseSync
    {
        Synced,
        Unsynced,
    }

    public enum AnimationNodePlayMode
    {
        Loop,
        PingPong,
        OnceAndHold,
        OnceAndReset,
    }

    public enum AnimationNodeTransitionType
    {
        CrossFade,
        InertialBlend,
        DeadBlend,
    }

    public enum AnimationNodeTransitionWhen
    {
        Finished,
        BeforeFinished,
    }

    public enum AnimationNodeType
    {
        InvalidNode,
        AddNode,
        OverNode,
        Blend1DNode,
        Blend2DNode,
        ClipNode,
        GraphOutput,
        MaskNode,
        PrioritySelectNode,
        RandomSequenceNode,
        SelectNode,
        SequenceNode,
        SpeedNode,
        SubtractNode,
        OneShotNode,
        CompositeNode,
        StateMachineNode,
    }

    public enum AnimationNodeWaitFor
    {
        Finished,
        Trigger,
    }

    public enum AnimationPriority
    {
        Idle,
        Movement,
        Action,
        Action2,
        Action3,
        Action4,
        Core = 1000,
    }

    public enum AnimationValueNodeType
    {
        Invalid,
        Expression,
        FeatureMatching,
    }

    public enum AnimatorRetargetingMode
    {
        Default,
        Disabled,
        Enabled,
    }

    public enum AnnotationChannelContentPreference
    {
        None,
        All,
        Unknown,
    }

    public enum AnnotationEditingMode
    {
        None,
        PlacingNew,
        WritingNew,
    }

    public enum AnnotationPlaceContentPreference
    {
        None,
        All,
        MentionsAndReplies,
        Unknown,
    }

    public enum AnnotationRequestStatus
    {
        Success,
        Loading,
        ErrorInternalFailure,
        ErrorNotFound,
        ErrorModerated,
    }

    public enum AnnotationRequestType
    {
        Unknown,
        Create,
        Resolve,
        Delete,
        Edit,
    }

    public enum AntiAliasing
    {
        Disabled,
        Enabled,
    }

    public enum AppLifecycleManagerState
    {
        Detached,
        Active,
        Inactive,
        Hidden,
    }

    public enum AppShellActionType
    {
        None,
        OpenApp,
        TapChatTab,
        TapConversationEntry,
        TapAvatarTab,
        ReadConversation,
        TapGamePageTab,
        TapHomePageTab,
        GamePageLoaded,
        HomePageLoaded,
        AvatarEditorPageLoaded,
        HomePageInteractive,
        TapCampaignPageTab,
        CampaignPageLoaded,
    }

    public enum AppShellFeature
    {
        None,
        Chat,
        AvatarEditor,
        GamePage,
        HomePage,
        More,
        Landing,
        WatchPage,
    }

    public enum AppUpdateStatus
    {
        Unknown,
        NotSupported,
        Failed,
        NotAvailable,
        Available,
        AvailableBoundChannel,
        AvailableBetaProgram,
    }

    public enum ApplyShadowMode
    {
        Shape,
        Text,
    }

    public enum ApplyStrokeMode
    {
        Contextual,
        Border,
    }

    public enum AspectType
    {
        FitWithinMaxSize,
        ScaleWithParentSize,
    }

    public enum AssetCreatorType
    {
        User,
        Group,
    }

    public enum AssetFetchStatus
    {
        Success,
        Failure,
        None,
        Loading,
        TimedOut,
    }

    public enum AssetRepresentation
    {
        FullLength,
        ShortPreview,
    }

    public enum AssetType
    {
        Image = 1,
        TShirt,
        Audio,
        Mesh,
        Lua,
        Hat = 8,
        Place,
        Model,
        Shirt,
        Pants,
        Decal,
        Head = 17,
        Face,
        Gear,
        Badge = 21,
        Animation = 24,
        Torso = 27,
        RightArm,
        LeftArm,
        LeftLeg,
        RightLeg,
        Package,
        GamePass = 34,
        Plugin = 38,
        MeshPart = 40,
        HairAccessory,
        FaceAccessory,
        NeckAccessory,
        ShoulderAccessory,
        FrontAccessory,
        BackAccessory,
        WaistAccessory,
        ClimbAnimation,
        DeathAnimation,
        FallAnimation,
        IdleAnimation,
        JumpAnimation,
        RunAnimation,
        SwimAnimation,
        WalkAnimation,
        PoseAnimation,
        EarAccessory,
        EyeAccessory,
        EmoteAnimation = 61,
        Video,
        TShirtAccessory = 64,
        ShirtAccessory,
        PantsAccessory,
        JacketAccessory,
        SweaterAccessory,
        ShortsAccessory,
        LeftShoeAccessory,
        RightShoeAccessory,
        DressSkirtAccessory,
        FontFamily,
        EyebrowAccessory = 76,
        EyelashAccessory,
        MoodAnimation,
        DynamicHead,
        FaceMakeup = 88,
        LipMakeup,
        EyeMakeup,
        AvatarBackground = 92,
        TextDocument,
        AnimatedImage = 95,
        ComputeFunction,
        SpawnEffect,
    }

    public enum AssetTypeVerification
    {
        Default = 1,
        ClientOnly,
        Always,
    }

    public enum AudioApiRollout
    {
        Disabled,
        Automatic,
        Enabled,
    }

    public enum AudioCaptureMode
    {
    }

    public enum AudioChannelLayout
    {
        Mono,
        Stereo,
        Quad,
        Surround_5,
        Surround_5_1,
        Surround_7_1,
        Surround_7_1_4,
    }

    public enum AudioFilterType
    {
        Peak,
        LowShelf,
        HighShelf,
        Lowpass12dB,
        Lowpass24dB,
        Lowpass48dB,
        Highpass12dB,
        Highpass24dB,
        Highpass48dB,
        Bandpass,
        Notch,
        Lowpass6dB,
    }

    public enum AudioPositionType
    {
        Parent,
        Instance,
    }

    public enum AudioSampleFormat
    {
        Int16,
        Float32,
    }

    public enum AudioSimulationFidelity
    {
        None,
        Automatic,
    }

    public enum AudioSortType
    {
        Relevance = 1,
        MostUsed,
        Trending,
        RecentlyCreated,
        ShortestToLongest,
        LongestToShortest,
    }

    public enum AudioSubType
    {
        Music = 1,
        SoundEffect,
    }

    public enum AudioWindowSize
    {
        Small,
        Medium,
        Large,
    }

    public enum AuthorityMode
    {
        Server,
        Automatic,
    }

    public enum AutomaticSize
    {
        None,
        X,
        Y,
        XY,
    }

    public enum AvatarAssetType
    {
        TShirt = 2,
        Hat = 8,
        Shirt = 11,
        Pants,
        Head = 17,
        Face,
        Gear,
        Torso = 27,
        RightArm,
        LeftArm,
        LeftLeg,
        RightLeg,
        HairAccessory = 41,
        FaceAccessory,
        NeckAccessory,
        ShoulderAccessory,
        FrontAccessory,
        BackAccessory,
        WaistAccessory,
        ClimbAnimation,
        FallAnimation = 50,
        IdleAnimation,
        JumpAnimation,
        RunAnimation,
        SwimAnimation,
        WalkAnimation,
        EmoteAnimation = 61,
        TShirtAccessory = 64,
        ShirtAccessory,
        PantsAccessory,
        JacketAccessory,
        SweaterAccessory,
        ShortsAccessory,
        LeftShoeAccessory,
        RightShoeAccessory,
        DressSkirtAccessory,
        EyebrowAccessory = 76,
        EyelashAccessory,
        MoodAnimation,
        DynamicHead,
        FaceMakeup = 88,
        LipMakeup,
        EyeMakeup,
        AvatarBackground = 92,
        SpawnEffect = 97,
    }

    public enum AvatarChatServiceFeature
    {
        None,
        UniverseAudio,
        UniverseVideo,
        PlaceAudio = 4,
        PlaceVideo = 8,
        UserAudioEligible = 16,
        UserAudio = 32,
        UserVideoEligible = 64,
        UserVideo = 128,
        UserBanned = 256,
        UserVerifiedForVoice = 512,
    }

    public enum AvatarContextMenuOption
    {
        Friend,
        Chat,
        Emote,
        InspectMenu,
    }

    public enum AvatarEffectType
    {
        None,
        Spawn,
    }

    public enum AvatarGenerationError
    {
        None,
        Unknown,
        DownloadFailed,
        Canceled,
        Offensive,
        Timeout,
        JobNotFound,
    }

    public enum AvatarItemType
    {
        Asset = 1,
        Bundle,
    }

    public enum AvatarPromptResult
    {
        Success = 1,
        PermissionDenied,
        Failed,
    }

    public enum AvatarSettingsAccessoryLimitMethod
    {
        Scale,
        Remove,
        PreviewScale,
        PreviewRemove,
    }

    public enum AvatarSettingsAccessoryMode
    {
        PlayerChoice,
        CustomLimit,
    }

    public enum AvatarSettingsAnimationClipsMode
    {
        PlayerChoice,
        CustomClips,
    }

    public enum AvatarSettingsAnimationPacksMode
    {
        PlayerChoice,
        StandardR15,
        StandardR6,
    }

    public enum AvatarSettingsAppearanceMode
    {
        PlayerChoice,
        CustomParts,
        CustomBody,
    }

    public enum AvatarSettingsBuildMode
    {
        PlayerChoice,
        CustomBuild,
    }

    public enum AvatarSettingsCharacterControllerMode
    {
        LegacyHumanoid,
        LuaCharacterController,
    }

    public enum AvatarSettingsClothingMode
    {
        PlayerChoice,
        CustomLimit,
    }

    public enum AvatarSettingsCollisionMode
    {
        Default,
        SingleCollider,
        Legacy,
    }

    public enum AvatarSettingsCustomAccessoryMode
    {
        PlayerChoice,
        CustomAccessories,
    }

    public enum AvatarSettingsCustomBodyType
    {
        AvatarReference,
        BundleId,
    }

    public enum AvatarSettingsCustomClothingMode
    {
        PlayerChoice,
        CustomClothing,
    }

    public enum AvatarSettingsHitAndTouchDetectionMode
    {
        UseParts,
        UseCollider,
        UseHitbox,
    }

    public enum AvatarSettingsJumpMode
    {
        JumpHeight,
        JumpPower,
    }

    public enum AvatarSettingsLegacyCollisionMode
    {
        R6Colliders,
        InnerBoxColliders,
    }

    public enum AvatarSettingsScaleMode
    {
        PlayerChoice,
        CustomScale,
    }

    public enum AvatarSettingsTouchAndQueryDetectionMode
    {
        UseParts,
        UseCollider,
        UseHitbox,
    }

    public enum AvatarThumbnailCustomizationType
    {
        Closeup = 1,
        FullBody,
    }

    public enum AvatarUnificationMode
    {
        Default,
        Disabled,
        Enabled,
    }

    public enum Axis
    {
        X,
        Y,
        Z,
    }

    public enum BasicMeshPartShape
    {
        Capsule = 5,
        Cone,
        RoundedBox,
    }

    public enum BenefitType
    {
        DeveloperProduct,
        AvatarAsset,
        AvatarBundle,
    }

    public enum BinType
    {
        Script,
        GameTool,
        Grab,
        Clone,
        Hammer,
    }

    public enum BodyPart
    {
        Head,
        Torso,
        LeftArm,
        RightArm,
        LeftLeg,
        RightLeg,
    }

    public enum BodyPartR15
    {
        Head,
        UpperTorso,
        LowerTorso,
        LeftFoot,
        LeftLowerLeg,
        LeftUpperLeg,
        RightFoot,
        RightLowerLeg,
        RightUpperLeg,
        LeftHand,
        LeftLowerArm,
        LeftUpperArm,
        RightHand,
        RightLowerArm,
        RightUpperArm,
        RootPart,
        Unknown = 17,
    }

    public enum BorderMode
    {
        Outline,
        Middle,
        Inset,
    }

    public enum BorderStrokePosition
    {
        Outer,
        Center,
        Inner,
    }

    public enum BranchStatus
    {
        Draft,
        ReadyToMerge,
        Merged,
        Archived,
    }

    public enum BreakReason
    {
        Other,
        Error,
        SpecialBreakpoint,
        UserBreakpoint,
    }

    public enum BulkMoveMode
    {
        FireAllEvents,
        FireCFrameChanged,
    }

    public enum BundleType
    {
        BodyParts = 1,
        Animations,
        Shoes,
        DynamicHead,
        DynamicHeadAvatar,
    }

    public enum Button
    {
        Dismount = 8,
        Jump = 32,
    }

    public enum ButtonStyle
    {
        Custom,
        RobloxButtonDefault,
        RobloxButton,
        RobloxRoundButton,
        RobloxRoundDefaultButton,
        RobloxRoundDropdownButton,
    }

    public enum CageType
    {
        Inner,
        Outer,
    }

    public enum CameraMode
    {
        Classic,
        LockFirstPerson,
    }

    public enum CameraPanMode
    {
        Classic,
        EdgeBump,
    }

    public enum CameraType
    {
        Fixed,
        Attach,
        Watch,
        Track,
        Follow,
        Custom,
        Scriptable,
        Orbital,
    }

    public enum CanCollaborateError
    {
        Invalid,
        None,
        NotAgeVerified,
        OutsideAgeBucket,
        TooManyCollaborators,
        PCBlock,
        NotFound,
        OutsideOwnerAgeBucket,
        NotAuthorized,
        OutsideAgeBucketTcPc,
        OtherCollaboratorSettingsPreventTrust,
        AgeVerificationCountryBlocked,
        OtherUserCannotCollaborate,
    }

    public enum CaptureGalleryPermission
    {
        ReadAndUpload,
    }

    public enum CaptureType
    {
        Screenshot = 1,
        Video,
    }

    public enum CatalogCategoryFilter
    {
        None = 1,
        Featured,
        Collectibles,
        CommunityCreations,
        Premium,
        Recommended,
    }

    public enum CatalogSortAggregation
    {
        Past12Hours = 1,
        PastDay,
        Past3Days,
        PastWeek,
        PastMonth,
        AllTime,
    }

    public enum CatalogSortType
    {
        Relevance = 1,
        PriceHighToLow,
        PriceLowToHigh,
        MostFavorited = 5,
        RecentlyCreated,
        Bestselling,
    }

    public enum CellBlock
    {
        Solid,
        VerticalWedge,
        CornerWedge,
        InverseCornerWedge,
        HorizontalWedge,
    }

    public enum CellMaterial
    {
        Empty,
        Grass,
        Sand,
        Brick,
        Granite,
        Asphalt,
        Iron,
        Aluminum,
        Gold,
        WoodPlank,
        WoodLog,
        Gravel,
        CinderBlock,
        MossyStone,
        Cement,
        RedPlastic,
        BluePlastic,
        Water,
    }

    public enum CellOrientation
    {
        NegZ,
        X,
        Z,
        NegX,
    }

    public enum CenterDialogType
    {
        UnsolicitedDialog = 1,
        PlayerInitiatedDialog,
        ModalDialog,
        QuitDialog,
    }

    public enum CharacterControlMode
    {
        Default,
        Legacy,
        NoCharacterController,
        LuaCharacterController,
    }

    public enum ChatCallbackType
    {
        OnCreatingChatWindow = 1,
        OnClientSendingMessage,
        OnClientFormattingMessage,
        OnServerReceivingMessage = 17,
    }

    public enum ChatColor
    {
        Blue,
        Green,
        Red,
        White,
    }

    public enum ChatMode
    {
        Menu,
        TextAndMenu,
    }

    public enum ChatPrivacyMode
    {
        AllUsers,
        NoOne,
        Friends,
    }

    public enum ChatRestrictionStatus
    {
        Unknown,
        NotRestricted,
        Restricted,
    }

    public enum ChatStyle
    {
        Classic,
        Bubble,
        ClassicAndBubble,
    }

    public enum ChatVersion
    {
        LegacyChatService,
        TextChatService,
    }

    public enum ClientAnimatorThrottlingMode
    {
        Default,
        Disabled,
        Enabled,
    }

    public enum CloseReason
    {
        Unknown,
        RobloxMaintenance,
        DeveloperShutdown,
        DeveloperUpdate,
        ServerEmpty,
        OutOfMemory,
        Moderation,
    }

    public enum CollaboratorStatus
    {
        None,
        Editing3D,
        Scripting,
        PrivateScripting,
    }

    public enum CollisionFidelity
    {
        Default,
        Hull,
        Box,
        PreciseConvexDecomposition,
        Tunable,
    }

    public enum CommandPermission
    {
        Plugin,
        LocalUser,
    }

    public enum CompositeValueCurveType
    {
        ColorRGB,
        ColorHSV,
        NumberRange,
        Rect,
        UDim,
        UDim2,
        Vector2,
        Vector3,
    }

    public enum CompressionAlgorithm
    {
        Zstd,
    }

    public enum ComputerCameraMovementMode
    {
        Default,
        Classic,
        Follow,
        Orbital,
        CameraToggle,
    }

    public enum ComputerMovementMode
    {
        Default,
        KeyboardMouse,
        ClickToMove,
    }

    public enum ConfigSnapshotErrorState
    {
        None,
        LoadFailed,
    }

    public enum ConnectionError
    {
        OK,
        Unknown,
        ConnectErrors,
        AlreadyConnected,
        NoFreeIncomingConnections,
        ConnectionBanned,
        InvalidPassword,
        IncompatibleProtocolVersion,
        IPRecentlyConnected,
        OurSystemRequiresSecurity,
        SecurityKeyMismatch,
        DisconnectErrors = 256,
        DisconnectBadhash,
        DisconnectSecurityKeyMismatch,
        DisconnectProtocolMismatch,
        DisconnectReceivePacketError,
        DisconnectReceivePacketStreamError,
        DisconnectSendPacketError,
        DisconnectIllegalTeleport,
        DisconnectDuplicatePlayer,
        DisconnectDuplicateTicket,
        DisconnectTimeout,
        DisconnectLuaKick,
        DisconnectOnRemoteSysStats,
        DisconnectHashTimeout,
        DisconnectCloudEditKick,
        DisconnectPlayerless,
        DisconnectNewSecurityKeyMismatch,
        DisconnectEvicted,
        DisconnectDevMaintenance,
        DisconnectRobloxMaintenance,
        DisconnectRejoin,
        DisconnectConnectionLost,
        DisconnectIdle,
        DisconnectRaknetErrors,
        DisconnectWrongVersion,
        DisconnectBySecurityPolicy,
        DisconnectBlockedIP,
        DisconnectClientFailure = 284,
        DisconnectClientRequest,
        DisconnectPrivateServerKickout,
        DisconnectModeratedGame,
        ServerShutdown,
        ServerOutOfMemory,
        ReplicatorTimeout,
        PlayerRemoved,
        DisconnectOutOfMemoryKeepPlayingLeave,
        DisconnectRomarkEndOfTest,
        DisconnectCollaboratorPermissionRevoked,
        DisconnectCollaboratorUnderage,
        NetworkInternal,
        NetworkSend,
        NetworkTimeout,
        NetworkMisbehavior,
        NetworkSecurity,
        ReplacementReady,
        ServerEmpty,
        PhantomFreeze,
        AndroidAnticheatKick,
        AndroidEmulatorKick,
        AndroidRootedKick,
        ScreentimeLockoutKick,
        DisconnectionNotification,
        DisconnectVerboselyModeratedGame,
        DisconnectCollaboratorNotAgeVerified,
        DisconnectCollaboratorTrustedConnectionsRequired,
        DisconnectCollaboratorOwnerActionRequired,
        DisconnectCollaboratorTooManyCollaborators,
        DisconnectCollaboratorUnknownError,
        DisconnectCollaboratorRequestedEviction,
        DisconnectCollaboratorTrustedConnectionsRequiredPC,
        DisconnectRemoteAttestationUnsupported,
        DisconnectRemoteAttestationGeneralFailure,
        DisconnectRemoteAttestationTimeout,
        DisconnectRemoteAttestationOSOutOfDate,
        DisconnectRemoteAttestationBootValidationFailure,
        PlacelaunchErrors = 512,
        PlacelaunchDisabled = 515,
        PlacelaunchError,
        PlacelaunchGameEnded,
        PlacelaunchGameFull,
        PlacelaunchUserLeft = 522,
        PlacelaunchRestricted,
        PlacelaunchUnauthorized,
        PlacelaunchFlooded,
        PlacelaunchHashExpired,
        PlacelaunchHashException,
        PlacelaunchPartyCannotFit,
        PlacelaunchHttpError,
        PlacelaunchUserPrivacyUnauthorized = 533,
        PlacelaunchVipOwnerNotPresent = 541,
        PlacelaunchAgeVerificationRequired,
        PlacelaunchParentalApprovalRequired,
        PlacelaunchCoreGated,
        PlacelaunchCollaborationCoreGated,
        PlacelaunchCreatorBan = 600,
        PlacelaunchDeviceBlock,
        PlacelaunchCustomMessage = 610,
        PlacelaunchOtherError,
        TeleportErrors = 768,
        TeleportFailure,
        TeleportGameNotFound,
        TeleportGameEnded,
        TeleportGameFull,
        TeleportUnauthorized,
        TeleportFlooded,
        TeleportIsTeleporting,
        TransportErrors = 1024,
        DisconnectTransportIoError,
        DisconnectTransportIoInternetError,
        DisconnectTransportProtocolError,
        DisconnectTransportNgtcp2Error,
        DisconnectTransportQuicError,
        DisconnectTransportRnaError,
    }

    public enum ConnectionState
    {
        Connected,
        Disconnected,
    }

    public enum ContentExportFormat
    {
        Gltf,
        Obj,
    }

    public enum ContentExportIssue
    {
        PermissionNotGranted,
        GeometryUnavailable,
        TextureUnavailable,
        BonesCollapsed,
        SkinningUnavailable,
        InvalidSkinningData,
    }

    public enum ContentSourceType
    {
        None,
        Uri,
        Object,
        Opaque,
    }

    public enum ContextActionPriority
    {
        Low = 1000,
        Medium = 2000,
        High = 3000,
    }

    public enum ContextActionResult
    {
        Sink,
        Pass,
    }

    public enum ControlMode
    {
        Classic,
        MouseLockSwitch,
    }

    public enum CoreGuiType
    {
        PlayerList,
        Health,
        Backpack,
        Chat,
        All,
        EmotesMenu,
        SelfView,
        Captures,
        AvatarSwitcher,
        ExperienceShop,
    }

    public enum CreateAssetResult
    {
        Success = 1,
        PermissionDenied,
        UploadFailed,
        Unknown,
    }

    public enum CreateContentResult
    {
        Success = 1,
        PermissionDenied,
        UploadFailed,
        StorageLimitExceeded,
        Unknown,
    }

    public enum CreateOutfitFailure
    {
        InvalidName = 1,
        OutfitLimitReached,
        Other,
    }

    public enum CreatorType
    {
        User,
        Group,
    }

    public enum CreatorTypeFilter
    {
        User,
        Group,
        All,
    }

    public enum CurrencyType
    {
        Default,
        Robux,
        Tix,
    }

    public enum CustomCameraMode
    {
        Default,
        Classic,
        Follow,
    }

    public enum DataModelChangeType
    {
        Add,
        Remove,
        Modify,
        AddPackage,
    }

    public enum DataModelExtractorFileType
    {
        PlaceFile,
        FirstSlice,
        NonFirstSlice,
    }

    public enum DataStoreRequestType
    {
        GetAsync,
        SetIncrementAsync,
        UpdateAsync,
        GetSortedAsync,
        SetIncrementSortedAsync,
        OnUpdate,
        ListAsync,
        GetVersionAsync,
        RemoveVersionAsync,
        StandardRead,
        StandardWrite,
        StandardList,
        StandardRemove,
        OrderedRead,
        OrderedWrite,
        OrderedList,
        OrderedRemove,
    }

    public enum DebugBreakModeType
    {
        Never,
        Always,
        Unhandled,
    }

    public enum DebuggerResumeType
    {
        StepInto,
        StepOut,
        StepOver,
        Resume,
    }

    public enum DevCameraOcclusionMode
    {
        Zoom,
        Invisicam,
    }

    public enum DevComputerCameraMovementMode
    {
        UserChoice,
        Classic,
        Follow,
        Orbital,
        CameraToggle,
    }

    public enum DevComputerMovementMode
    {
        UserChoice,
        KeyboardMouse,
        ClickToMove,
        Scriptable,
    }

    public enum DevTouchCameraMovementMode
    {
        UserChoice,
        Classic,
        Follow,
        Orbital,
    }

    public enum DevTouchMovementMode
    {
        UserChoice,
        Thumbstick,
        DPad,
        Thumbpad,
        ClickToMove,
        Scriptable,
        DynamicThumbstick,
    }

    public enum DeveloperMemoryTag
    {
        Internal,
        HttpCache,
        Instances,
        Signals,
        LuaHeap,
        Script,
        PhysicsCollision,
        BaseParts,
        GraphicsSolidModels,
        GraphicsMeshParts = 10,
        GraphicsParticles,
        GraphicsParts,
        GraphicsSpatialHash,
        GraphicsTerrain,
        GraphicsTexture,
        GraphicsTextureCharacter,
        Sounds,
        StreamingSounds,
        TerrainVoxels,
        Gui = 21,
        Animation,
        Navigation,
        GeometryCSG,
        GraphicsSlimModels,
    }

    public enum DeviceFeatureType
    {
        DeviceCapture,
        InExperienceFAE,
    }

    public enum DeviceForm
    {
        Console,
        Phone,
        Tablet,
        Desktop,
        VR,
    }

    public enum DeviceLevel
    {
        Low,
        Medium,
        High,
    }

    public enum DeviceSimulatorScalingMode
    {
        ScaleToPhysicalSize,
        ActualResolution,
        FitToWindow,
    }

    public enum DeviceType
    {
        Unknown,
        Desktop,
        Tablet,
        Phone,
        TV,
    }

    public enum DialogBehaviorType
    {
        SinglePlayer,
        MultiplePlayers,
    }

    public enum DialogPurpose
    {
        Quest,
        Help,
        Shop,
    }

    public enum DialogTone
    {
        Neutral,
        Friendly,
        Enemy,
    }

    public enum DigitsRigDescriptionSide
    {
        None,
        Left,
        Right,
    }

    public enum DiscountType
    {
        Uncategorized,
    }

    public enum DisplayScalingMode
    {
        Default,
        Legacy,
        Responsive,
    }

    public enum DisplaySize
    {
        Small,
        Medium,
        Large,
    }

    public enum DistanceAttenuationMode
    {
        Custom,
        InverseTapered,
        Linear,
        LinearSquared,
        Inverse,
    }

    public enum DomainType
    {
        Experience = 1,
        Group,
        OAuth,
        Global,
    }

    public enum DominantAxis
    {
        Width,
        Height,
    }

    public enum DragDetectorDragStyle
    {
        TranslateLine,
        TranslatePlane,
        TranslatePlaneOrLine,
        TranslateLineOrPlane,
        TranslateViewPlane,
        RotateAxis,
        RotateTrackball,
        Scriptable,
        BestForDevice,
    }

    public enum DragDetectorPermissionPolicy
    {
        Nobody,
        Everybody,
        Scriptable,
    }

    public enum DragDetectorResponseStyle
    {
        Geometric,
        Physical,
        Custom,
    }

    public enum DraggingScrollBar
    {
        None,
        Horizontal,
        Vertical,
    }

    public enum EasingDirection
    {
        In,
        Out,
        InOut,
    }

    public enum EasingStyle
    {
        Linear,
        Sine,
        Back,
        Quad,
        Quart,
        Quint,
        Bounce,
        Elastic,
        Exponential,
        Circular,
        Cubic,
        Bezier,
        Spring,
    }

    public enum EditableStatus
    {
        Unknown,
        Allowed,
        Disallowed,
    }

    public enum ElasticBehavior
    {
        WhenScrollable,
        Always,
        Never,
    }

    public enum EmitterPositionType
    {
        Parent,
        Instance,
    }

    public enum EngagementLevel
    {
        Unknown,
        Inactive,
        Low,
        Medium,
        High,
    }

    public enum EngineFolder
    {
        Screenshots,
        Videos,
        Logs,
        ClientSettings,
    }

    public enum EnviromentalPhysicsThrottle
    {
        DefaultAuto,
        Disabled,
        Always,
        Skip2,
        Skip4,
        Skip8,
        Skip16,
    }

    public enum ExperienceActivationStatus
    {
        Unknown,
        New,
        Active,
        Lapsed,
        Reactivated,
    }

    public enum ExperienceAuthScope
    {
        DefaultScope,
        CreatorAssetsCreate,
    }

    public enum ExperienceEventStatus
    {
        Active,
        Cancelled,
        Moderated,
        Unpublished,
        Unknown,
    }

    public enum ExperienceRatingResult
    {
        Completed = 1,
        Dismissed,
        NotAllowed,
        Failed,
    }

    public enum ExperienceStateCaptureSelectionMode
    {
        Default,
        SafetyHighlightMode,
    }

    public enum ExperienceStateRecordingLoadMode
    {
        NewReplay,
        ContiguousSlice,
        NoncontiguousSlice,
    }

    public enum ExperienceStateRecordingLoadSourceType
    {
        S3Url,
        File,
    }

    public enum ExperienceStateRecordingPlaybackMode
    {
        Undefined,
        Stopped,
        Playing,
        Rewinding,
    }

    public enum ExplosionType
    {
        NoCraters,
        Craters,
    }

    public enum FACSDataLod
    {
        LOD0,
        LOD1,
        LODCount,
    }

    public enum FacialAgeEstimationResultType
    {
        Complete,
        Cancel,
        Error,
    }

    public enum FacialAnimationStreamingState
    {
        None,
        Audio,
        Video,
        Place = 4,
        Server = 8,
    }

    public enum FacsActionUnit
    {
        ChinRaiserUpperLip,
        ChinRaiser,
        FlatPucker,
        Funneler,
        LowerLipSuck,
        LipPresser,
        LipsTogether,
        MouthLeft,
        MouthRight,
        Pucker,
        UpperLipSuck,
        LeftCheekPuff,
        LeftDimpler,
        LeftLipCornerDown,
        LeftLowerLipDepressor,
        LeftLipCornerPuller,
        LeftLipStretcher,
        LeftUpperLipRaiser,
        RightCheekPuff,
        RightDimpler,
        RightLipCornerDown,
        RightLowerLipDepressor,
        RightLipCornerPuller,
        RightLipStretcher,
        RightUpperLipRaiser,
        JawDrop,
        JawLeft,
        JawRight,
        Corrugator,
        LeftBrowLowerer,
        LeftOuterBrowRaiser,
        LeftNoseWrinkler,
        LeftInnerBrowRaiser,
        RightBrowLowerer,
        RightOuterBrowRaiser,
        RightInnerBrowRaiser,
        RightNoseWrinkler,
        EyesLookDown,
        EyesLookLeft,
        EyesLookUp,
        EyesLookRight,
        LeftCheekRaiser,
        LeftEyeUpperLidRaiser,
        LeftEyeClosed,
        RightCheekRaiser,
        RightEyeUpperLidRaiser,
        RightEyeClosed,
        TongueDown,
        TongueOut,
        TongueUp,
    }

    public enum FeatureChannelEncoding
    {
        Float32,
        Float16,
    }

    public enum FeatureMatchingSource
    {
        Input,
        Continuity,
        Ignore,
    }

    public enum FeatureNormalization
    {
        None,
        StandardScore,
        UnitL2,
    }

    public enum FeatureRestrictionAbuseVector
    {
        ExperienceChat,
        Communication,
    }

    public enum FeatureSelectionMode
    {
        Nearest,
        WeightedRandom,
    }

    public enum FeedbackType
    {
        Feedback,
        PlayerSupport,
    }

    public enum FieldOfViewMode
    {
        Vertical,
        Diagonal,
        MaxAxis,
    }

    public enum FillDirection
    {
        Horizontal,
        Vertical,
    }

    public enum FilterResult
    {
        Accepted,
        Rejected,
    }

    public enum FilterType
    {
        Exclude,
        Include,
    }

    public enum FinishRecordingOperation
    {
        Cancel,
        Commit,
        Append,
    }

    public enum FluidFidelity
    {
        Automatic,
        UseCollisionGeometry,
        UsePreciseGeometry,
    }

    public enum FluidForces
    {
        Default,
        Experimental,
    }

    public enum FollowTwistBoneAxisMode
    {
        Local,
        Follower,
        StartToEndBone,
    }

    public enum Font
    {
        Legacy,
        Arial,
        ArialBold,
        SourceSans,
        SourceSansBold,
        SourceSansLight,
        SourceSansItalic,
        Bodoni,
        Garamond,
        Cartoon,
        Code,
        Highway,
        SciFi,
        Arcade,
        Fantasy,
        Antique,
        SourceSansSemibold,
        Gotham,
        GothamMedium,
        GothamBold,
        GothamBlack,
        AmaticSC,
        Bangers,
        Creepster,
        DenkOne,
        Fondamento,
        FredokaOne,
        GrenzeGotisch,
        IndieFlower,
        JosefinSans,
        Jura,
        Kalam,
        LuckiestGuy,
        Merriweather,
        Michroma,
        Nunito,
        Oswald,
        PatrickHand,
        PermanentMarker,
        Roboto,
        RobotoCondensed,
        RobotoMono,
        Sarpanch,
        SpecialElite,
        TitilliumWeb,
        Ubuntu,
        BuilderSans,
        BuilderSansMedium,
        BuilderSansBold,
        BuilderSansExtraBold,
        Arimo,
        ArimoBold,
        Unknown = 100,
    }

    public enum FontSize
    {
        Size8,
        Size9,
        Size10,
        Size11,
        Size12,
        Size14,
        Size18,
        Size24,
        Size36,
        Size48,
        Size28,
        Size32,
        Size42,
        Size60,
        Size96,
    }

    public enum FontStyle
    {
        Normal,
        Italic,
    }

    public enum FontWeight
    {
        Thin = 100,
        ExtraLight = 200,
        Light = 300,
        Regular = 400,
        Medium = 500,
        SemiBold = 600,
        Bold = 700,
        ExtraBold = 800,
        Heavy = 900,
    }

    public enum ForceLimitMode
    {
        Magnitude,
        PerAxis,
    }

    public enum FormFactor
    {
        Symmetric,
        Brick,
        Plate,
        Custom,
    }

    public enum FrameStyle
    {
        Custom,
        ChatBlue,
        RobloxSquare,
        RobloxRound,
        ChatGreen,
        ChatRed,
        DropShadow,
    }

    public enum FriendRequestEvent
    {
        Issue,
        Revoke,
        Accept,
        Deny,
    }

    public enum FriendStatus
    {
        Unknown,
        NotFriend,
        Friend,
        FriendRequestSent,
        FriendRequestReceived,
    }

    public enum FriendsCallingEndReason
    {
        None,
        LocalHangup,
        RemoteHangup,
        Missed,
        Declined,
        Failed,
        Canceled,
        NoReason,
    }

    public enum FriendsCallingParticipantErrors
    {
        None,
        Unknown,
        ConnectionFailed,
        PublishFailed,
        PermissionDenied,
    }

    public enum FriendsCallingParticipantLeaveReason
    {
        None,
        Hangup,
        Declined,
        Missed,
        Removed,
        Failed,
        TimedOut,
    }

    public enum FriendsCallingParticipantStatus
    {
        Invited,
        Ringing,
        Joined,
        Declined,
        Left,
        Removed,
        Ineligible,
        TimedOut,
        Muted,
    }

    public enum FriendsCallingPhase
    {
        Idle,
        Ringing,
        Active,
        Ended,
    }

    public enum FrustumStreamingMode
    {
        Default,
        Enabled,
        Disabled,
        Automatic,
    }

    public enum FunctionalTestResult
    {
        Passed,
        Warning,
        Error,
    }

    public enum GameAvatarType
    {
        R6,
        R15,
        PlayerChoice,
    }

    public enum GamepadType
    {
        Unknown,
        PS4,
        PS5,
        XboxOne,
    }

    public enum GearGenreSetting
    {
        AllGenres,
        MatchingGenreOnly,
    }

    public enum GearType
    {
        MeleeWeapons,
        RangedWeapons,
        Explosives,
        PowerUps,
        NavigationEnhancers,
        MusicalInstruments,
        SocialItems,
        BuildingTools,
        Transport,
    }

    public enum GenerateMomentTextResult
    {
        Success,
        Pending,
        Failed,
        Filtered,
    }

    public enum Genre
    {
        All,
        TownAndCity,
        Fantasy,
        SciFi,
        Ninja,
        Scary,
        Pirate,
        Adventure,
        Sports,
        Funny,
        WildWest,
        War,
        SkatePark,
        Tutorial,
    }

    public enum GradientTileMode
    {
        Clamp,
        Repeat,
        Mirror,
    }

    public enum GradientType
    {
        Linear,
        Radial,
        Conical,
        Elliptical,
    }

    public enum GraphicsOptimizationMode
    {
        Performance,
        Balanced,
        Quality,
    }

    public enum GroupMembershipStatus
    {
        None,
        Joined,
        JoinRequestPending,
        AlreadyMember,
    }

    public enum GuiNavigationDirection
    {
        None,
        Up,
        Down,
        Left,
        Right,
        Forward,
        Backward,
    }

    public enum GuiState
    {
        Idle,
        Hover,
        Press,
        NonInteractable,
    }

    public enum GuiType
    {
        Core,
        Custom,
        PlayerNameplates,
        CustomBillboards,
        CoreBillboards,
    }

    public enum HandlesStyle
    {
        Resize,
        Movement,
    }

    public enum HapticEffectType
    {
        Custom,
        UIHover,
        UIClick,
        UINotification,
        GameplayExplosion,
        GameplayCollision,
    }

    public enum HashAlgorithm
    {
        Blake2b,
        Blake3,
        Md5,
        Sha1,
        Sha256,
    }

    public enum HighlightDepthMode
    {
        AlwaysOnTop,
        Occluded,
    }

    public enum HorizontalAlignment
    {
        Center,
        Left,
        Right,
    }

    public enum HttpCachePolicy
    {
        None,
        Full,
        DataOnly,
        Default,
        InternalRedirectRefresh,
    }

    public enum HttpCompression
    {
        None,
        Gzip,
    }

    public enum HttpContentType
    {
        ApplicationJson,
        ApplicationXml,
        ApplicationUrlEncoded,
        TextPlain,
        TextXml,
    }

    public enum HttpError
    {
        OK,
        InvalidUrl,
        DnsResolve,
        ConnectFail,
        OutOfMemory,
        TimedOut,
        TooManyRedirects,
        InvalidRedirect,
        NetFail,
        Aborted,
        SslConnectFail,
        SslVerificationFail,
        Unknown,
        ConnectionClosed,
        ServerProtocolError,
        CreatorEnvironmentsNotSupportedByService,
        InactivityTimeout,
        TooManyOutstandingRequests,
        InvalidRangeResponse,
    }

    public enum HttpRequestType
    {
        Default,
        MarketplaceService = 2,
        Players = 7,
        Chat = 15,
        Avatar,
        Analytics = 23,
        Localization = 25,
    }

    public enum HumanoidCollisionType
    {
        OuterBox,
        InnerBox,
    }

    public enum HumanoidDisplayDistanceType
    {
        Viewer,
        Subject,
        None,
    }

    public enum HumanoidHealthDisplayType
    {
        DisplayWhenDamaged,
        AlwaysOn,
        AlwaysOff,
    }

    public enum HumanoidRigType
    {
        R6,
        R15,
    }

    public enum HumanoidStateType
    {
        FallingDown,
        Ragdoll,
        GettingUp,
        Jumping,
        Swimming,
        Freefall,
        Flying,
        Landed,
        Running,
        RunningNoPhysics = 10,
        StrafingNoPhysics,
        Climbing,
        Seated,
        PlatformStanding,
        Dead,
        Physics,
        None = 18,
    }

    public enum IKCollisionsMode
    {
        NoCollisions,
        OtherMechanismsAnchored,
        IncludeContactedMechanisms,
    }

    public enum IKControlConstraintSupport
    {
        Default,
        Disabled,
        Enabled,
    }

    public enum IKControlType
    {
        Transform,
        Position,
        Rotation,
        LookAt,
    }

    public enum IXPLoadingStatus
    {
        None,
        Pending,
        Initialized,
        ErrorInvalidUser,
        ErrorConnection,
        ErrorJsonParse,
        ErrorTimedOut,
    }

    public enum ImageAlphaType
    {
        Default = 1,
        LockCanvasAlpha,
        LockCanvasColor,
    }

    public enum ImageCombineType
    {
        BlendSourceOver = 1,
        Overwrite,
        Add,
        Multiply,
        AlphaBlend,
        NormalMapBlend,
        Subtract,
        Darken,
        Lighten,
        Screen,
        Overlay,
        SoftLight,
        HardLight,
        Difference,
    }

    public enum InOut
    {
        Edge,
        Inset,
        Center,
    }

    public enum InfoType
    {
        Asset,
        Product,
        GamePass,
        Subscription,
        Bundle,
    }

    public enum InitialDockState
    {
        Top,
        Bottom,
        Left,
        Right,
        Float,
    }

    public enum InputActionType
    {
        Bool,
        Direction1D,
        Direction2D,
        Direction3D,
        ViewportPosition,
        CFrame,
    }

    public enum InputBindingType
    {
        Automatic,
        Scriptable,
    }

    public enum InputSink
    {
        None,
        Activate,
        All = 100,
    }

    public enum InputType
    {
        NoInput,
        Constant = 12,
        Sin,
    }

    public enum InstanceFileSyncStatus
    {
        NotSynced,
        Errored,
        SyncedAsRoot,
        SyncedAsDescendant,
        AncestorErrored,
    }

    public enum IntentReplicability
    {
    }

    public enum IntermediateMeshGenerationResult
    {
        HighQualityMesh,
    }

    public enum InternalVideoUsage
    {
        Default,
        WatchPage,
        HomeCarousel,
        FeatureTileAd,
        InterstitialAd,
    }

    public enum InterpolationThrottlingMode
    {
        Default,
        Disabled,
        Enabled,
    }

    public enum InviteState
    {
        Placed,
        Accepted,
        Declined,
        Missed,
    }

    public enum ItemLineAlignment
    {
        Automatic,
        Start,
        Center,
        End,
        Stretch,
    }

    public enum JoinSource
    {
        CreatedItemAttribution = 1,
    }

    public enum JointCreationMode
    {
        All,
        Surface,
        None,
    }

    public enum KeyCode
    {
        None,
        Backspace = 8,
        Tab,
        Clear = 12,
        Return,
        Pause = 19,
        Escape = 27,
        Space = 32,
        QuotedDouble = 34,
        Hash,
        Dollar,
        Percent,
        Ampersand,
        Quote,
        LeftParenthesis,
        RightParenthesis,
        Asterisk,
        Plus,
        Comma,
        Minus,
        Period,
        Slash,
        Zero,
        One,
        Two,
        Three,
        Four,
        Five,
        Six,
        Seven,
        Eight,
        Nine,
        Colon,
        Semicolon,
        LessThan,
        Equals,
        GreaterThan,
        Question,
        At,
        LeftBracket = 91,
        BackSlash,
        RightBracket,
        Caret,
        Underscore,
        Backquote,
        A,
        B,
        C,
        D,
        E,
        F,
        G,
        H,
        I,
        J,
        K,
        L,
        M,
        N,
        O,
        P,
        Q,
        R,
        S,
        T,
        U,
        V,
        W,
        X,
        Y,
        Z,
        LeftCurly,
        Pipe,
        RightCurly,
        Tilde,
        Delete,
        World0 = 160,
        World1,
        World2,
        World3,
        World4,
        World5,
        World6,
        World7,
        World8,
        World9,
        World10,
        World11,
        World12,
        World13,
        World14,
        World15,
        World16,
        World17,
        World18,
        World19,
        World20,
        World21,
        World22,
        World23,
        World24,
        World25,
        World26,
        World27,
        World28,
        World29,
        World30,
        World31,
        World32,
        World33,
        World34,
        World35,
        World36,
        World37,
        World38,
        World39,
        World40,
        World41,
        World42,
        World43,
        World44,
        World45,
        World46,
        World47,
        World48,
        World49,
        World50,
        World51,
        World52,
        World53,
        World54,
        World55,
        World56,
        World57,
        World58,
        World59,
        World60,
        World61,
        World62,
        World63,
        World64,
        World65,
        World66,
        World67,
        World68,
        World69,
        World70,
        World71,
        World72,
        World73,
        World74,
        World75,
        World76,
        World77,
        World78,
        World79,
        World80,
        World81,
        World82,
        World83,
        World84,
        World85,
        World86,
        World87,
        World88,
        World89,
        World90,
        World91,
        World92,
        World93,
        World94,
        World95,
        KeypadZero,
        KeypadOne,
        KeypadTwo,
        KeypadThree,
        KeypadFour,
        KeypadFive,
        KeypadSix,
        KeypadSeven,
        KeypadEight,
        KeypadNine,
        KeypadPeriod,
        KeypadDivide,
        KeypadMultiply,
        KeypadMinus,
        KeypadPlus,
        KeypadEnter,
        KeypadEquals,
        Up,
        Down,
        Right,
        Left,
        Insert,
        Home,
        End,
        PageUp,
        PageDown,
        F1,
        F2,
        F3,
        F4,
        F5,
        F6,
        F7,
        F8,
        F9,
        F10,
        F11,
        F12,
        F13,
        F14,
        F15,
        NumLock = 300,
        CapsLock,
        ScrollLock,
        RightShift,
        LeftShift,
        RightControl,
        LeftControl,
        RightAlt,
        LeftAlt,
        RightMeta,
        LeftMeta,
        LeftSuper,
        RightSuper,
        Mode,
        Compose,
        Help,
        Print,
        SysReq,
        Break,
        Menu,
        Power,
        Euro,
        Undo,
        ButtonX = 1000,
        ButtonY,
        ButtonA,
        ButtonB,
        ButtonR1,
        ButtonL1,
        ButtonR2,
        ButtonL2,
        ButtonR3,
        ButtonL3,
        ButtonStart,
        ButtonSelect,
        DPadLeft,
        DPadRight,
        DPadUp,
        DPadDown,
        Thumbstick1,
        Thumbstick2,
        Thumbstick1Up,
        Thumbstick1Down,
        Thumbstick1Left,
        Thumbstick1Right,
        Thumbstick2Up,
        Thumbstick2Down,
        Thumbstick2Left,
        Thumbstick2Right,
        MouseLeftButton,
        MouseRightButton,
        MouseMiddleButton,
        MouseBackButton,
        MouseNoButton,
        MouseX,
        MouseY,
        MousePosition,
        TouchPosition,
        MouseWheel,
        TrackpadPan = 1040,
        TrackpadPinch = 1045,
        MouseDelta = 1048,
        TouchDelta,
        TouchPinch,
        ButtonCenter,
        ButtonBack,
        ButtonUp,
        ButtonDown,
        ButtonLeft,
        ButtonRight,
        RotationRate = 1061,
        PitchRate,
        YawRate,
        RollRate,
        LinearAcceleration = 1070,
        Gravity = 1075,
        PitchTilt = 1080,
        RollTilt,
        SpatialOrientation,
    }

    public enum KeyCodeStringFormat
    {
        Default,
        Abbreviated,
    }

    public enum KeyInterpolationMode
    {
        Constant,
        Linear,
        Cubic,
    }

    public enum KeywordFilterType
    {
        Include,
        Exclude,
    }

    public enum KnownWindow
    {
        Main,
    }

    public enum LeftRight
    {
        Left,
        Center,
        Right,
    }

    public enum LightAttenuationMode
    {
        Legacy,
        Realistic,
    }

    public enum LightingStyle
    {
        Realistic,
        Soft,
    }

    public enum Limb
    {
        Head,
        Torso,
        LeftArm,
        RightArm,
        LeftLeg,
        RightLeg,
        Unknown,
    }

    public enum LineJoinMode
    {
        Round,
        Bevel,
        Miter,
    }

    public enum ListenerLocation
    {
        Default,
        None,
        Character,
        Camera,
    }

    public enum ListenerPositionType
    {
        Parent,
        Instance,
    }

    public enum ListenerType
    {
        Camera,
        CFrame,
        ObjectPosition,
        ObjectCFrame,
    }

    public enum LiveEditingAtomicUpdateResponse
    {
        Success,
        FailureGuidNotFound,
        FailureHashMismatch,
        FailureOperationIllegal,
    }

    public enum LiveEditingBroadcastMessageType
    {
        Normal,
        Warning,
        Error,
    }

    public enum LoadCharacterLayeredClothing
    {
        Default,
        Disabled,
        Enabled,
    }

    public enum LoadDynamicHeads
    {
        Default,
        Disabled,
        Enabled,
    }

    public enum LocationType
    {
        Character,
        Camera,
        ObjectPosition,
    }

    public enum LuauTypeCheckMode
    {
        Default,
        NoCheck,
        Nonstrict,
        Strict,
    }

    public enum MakeupType
    {
        Face,
        Lip,
        Eye,
    }

    public enum MarketplaceBulkPurchasePromptStatus
    {
        Completed = 1,
        Aborted,
        Error,
    }

    public enum MarketplaceItemPurchaseStatus
    {
        Success = 1,
        SystemError,
        AlreadyOwned,
        InsufficientRobux,
        QuantityLimitExceeded,
        QuotaExceeded,
        NotForSale,
        NotAvailableForPurchaser,
        PriceMismatch,
        SoldOut,
        PurchaserIsSeller,
        InsufficientMembership,
        PlaceInvalid,
    }

    public enum MarketplaceProductType
    {
        AvatarAsset = 1,
        AvatarBundle,
    }

    public enum MatchmakingType
    {
        Default = 1,
        XboxOnly,
        PlayStationOnly,
    }

    public enum Material
    {
        Plastic = 256,
        SmoothPlastic = 272,
        Neon = 288,
        Wood = 512,
        WoodPlanks = 528,
        Marble = 784,
        Basalt = 788,
        Slate = 800,
        CrackedLava = 804,
        Concrete = 816,
        Limestone = 820,
        Granite = 832,
        Pavement = 836,
        Brick = 848,
        Pebble = 864,
        Cobblestone = 880,
        Rock = 896,
        Sandstone = 912,
        CorrodedMetal = 1040,
        DiamondPlate = 1056,
        Foil = 1072,
        Metal = 1088,
        Grass = 1280,
        LeafyGrass = 1284,
        Sand = 1296,
        Fabric = 1312,
        Snow = 1328,
        Mud = 1344,
        Ground = 1360,
        Asphalt = 1376,
        Salt = 1392,
        Ice = 1536,
        Glacier = 1552,
        Glass = 1568,
        ForceField = 1584,
        Air = 1792,
        Water = 2048,
        Cardboard = 2304,
        Carpet,
        CeramicTiles,
        ClayRoofTiles,
        RoofShingles,
        Leather,
        Plaster,
        Rubber,
    }

    public enum MaterialPattern
    {
        Regular,
        Organic,
    }

    public enum MembershipType
    {
        None,
        BuildersClub,
        TurboBuildersClub,
        OutrageousBuildersClub,
        Premium,
    }

    public enum MemoryPressure
    {
        Normal,
        Critical,
        Severe,
    }

    public enum MergeConflictType
    {
        DivergedProperty,
        RemovedModifiedInstance,
        Cycle,
        DanglingParent,
        DanglingReference,
        PropertyConsistency,
    }

    public enum MergeResolution
    {
        None,
        UseSource,
        UseTarget,
        Manual,
    }

    public enum MergeStatus
    {
        None,
        Loading,
        Merging,
        Recovering,
    }

    public enum MeshAttribute
    {
        Vertex,
        Normal,
        Color,
        UV,
        Face,
    }

    public enum MeshPartHeadsAndAccessories
    {
        Default,
        Disabled,
        Enabled,
    }

    public enum MeshScaleUnit
    {
        Stud,
        Meter,
        CM,
        MM,
        Foot,
        Inch,
    }

    public enum MeshType
    {
        Head,
        Torso,
        Wedge,
        Sphere,
        Cylinder,
        FileMesh,
        Brick,
        Prism,
        Pyramid,
        ParallelRamp,
        RightAngleRamp,
        CornerWedge,
    }

    public enum MessageType
    {
        MessageOutput,
        MessageInfo,
        MessageWarning,
        MessageError,
    }

    public enum MetadataFieldType
    {
        UInt8,
        UInt16,
        UInt32,
        Float32,
        Int32,
        Int64,
        UInt64,
        Float64,
        Buffer,
        Vector3,
        CFrame,
        ContentId,
        TagMask32,
        Vector2,
    }

    public enum ModelLevelOfDetail
    {
        Automatic,
        StreamingMesh,
        Disabled,
        SLIM = 4,
    }

    public enum ModelStreamingBehavior
    {
        Default,
        Legacy,
        Improved,
    }

    public enum ModelStreamingMode
    {
        Default,
        Atomic,
        Persistent,
        PersistentPerPlayer,
        Nonatomic,
    }

    public enum ModerationResultCategory
    {
        ViolationDetected,
        Borderline,
        NoViolationDetected,
    }

    public enum ModerationResultLabel
    {
        Profanity = 9,
        HighSeverity,
        Bullying,
        Discrimination,
        Violence,
        RomanticOrSexual,
        Other = 100,
    }

    public enum ModerationStatus
    {
        ReviewedApproved = 1,
        ReviewedRejected,
        NotReviewed,
        NotApplicable,
        Invalid,
    }

    public enum ModifierKey
    {
        Shift,
        Ctrl,
        Alt,
        Meta,
    }

    public enum MouseBehavior
    {
        Default,
        LockCenter,
        LockCurrentPosition,
    }

    public enum MoveState
    {
        Stopped,
        Coasting,
        Pushing,
        Stopping,
        AirFree,
    }

    public enum MuteState
    {
        Unmuted,
        Muted,
    }

    public enum NameOcclusion
    {
        NoOcclusion,
        EnemyOcclusion,
        OccludeAll,
    }

    public enum NavigationGenerationScope
    {
        All,
        Include,
        Agent,
    }

    public enum NavigationModifierMode
    {
        Obstacle,
        Ignored,
        Excluded,
    }

    public enum NavigationPathFollowerStatus
    {
        Ready,
        Waiting,
        TraversingPath,
        TraversingLink,
        Arrived,
        Failed,
    }

    public enum NavigationPathStatus
    {
        Complete,
        Partial,
        InvalidStart,
        Canceled,
    }

    public enum NegateOperationHiddenHistory
    {
        None,
        NegatedUnion,
        NegatedIntersection,
    }

    public enum NetworkOwnership
    {
        Automatic,
        Manual,
        OnContact,
    }

    public enum NetworkStatus
    {
        Unknown,
        Connected,
        Disconnected,
    }

    public enum NoiseType
    {
        SimplexGabor,
    }

    public enum NormalId
    {
        Right,
        Top,
        Back,
        Left,
        Bottom,
        Front,
    }

    public enum NotificationButtonType
    {
        Primary,
        Secondary,
    }

    public enum OperationType
    {
        Null,
        Union,
        Subtraction,
        Intersection,
        Primitive,
    }

    public enum OrientationAlignmentMode
    {
        OneAttachment,
        TwoAttachment,
    }

    public enum OrthographicMode
    {
        Vertical,
        Horizontal,
        Diagonal,
        MaxAxis,
    }

    public enum OutfitSource
    {
        All = 1,
        Created,
        Purchased,
    }

    public enum OutfitType
    {
        All = 1,
        Avatar,
        DynamicHead,
        Shoes,
        Makeup,
    }

    public enum OverrideMouseIconBehavior
    {
        None,
        ForceShow,
        ForceHide,
    }

    public enum PackagePermission
    {
        None,
        NoAccess,
        Revoked,
        UseView,
        Edit,
        Own,
    }

    public enum PageMilestoneType
    {
        Interactive,
        SurfaceMounted,
        FunctionallyReady,
        SurfaceReady,
    }

    public enum PageType
    {
        AvatarEditor,
        Party,
        ExperienceDetail,
        AvatarMarketplace,
    }

    public enum PartType
    {
        Ball,
        Block,
        Cylinder,
        Wedge,
        CornerWedge,
        Capsule,
    }

    public enum ParticleEmitter2DEmissionMode
    {
        Point,
        BoundingBox,
    }

    public enum ParticleEmitterShape
    {
        Box,
        Sphere,
        Cylinder,
        Disc,
    }

    public enum ParticleEmitterShapeInOut
    {
        Outward,
        Inward,
        InAndOut,
    }

    public enum ParticleEmitterShapeStyle
    {
        Volume,
        Surface,
    }

    public enum ParticleFlipbookLayout
    {
        None,
        Grid2x2,
        Grid4x4,
        Grid8x8,
        Custom,
    }

    public enum ParticleFlipbookMode
    {
        Loop,
        OneShot,
        PingPong,
        Random,
    }

    public enum ParticleFlipbookTextureCompatible
    {
        NotCompatible,
        Compatible,
        Unknown,
    }

    public enum ParticleOrientation
    {
        FacingCamera,
        FacingCameraWorldUp,
        VelocityParallel,
        VelocityPerpendicular,
    }

    public enum PathStatus
    {
        Success,
        ClosestNoPath,
        ClosestOutOfRange,
        FailStartNotEmpty,
        FailFinishNotEmpty,
        NoPath,
    }

    public enum PathWaypointAction
    {
        Walk,
        Jump,
        Custom,
    }

    public enum PathfindingUseImprovedSearch
    {
        Default,
        Disabled,
        Enabled,
    }

    public enum PeoplePageLayout
    {
        Card,
        List,
    }

    public enum PhysicalConstraintType
    {
        AnimationConstraint,
        Motor6D,
    }

    public enum PhysicsSimulationRate
    {
        Fixed240Hz,
        Fixed120Hz,
        Fixed60Hz,
    }

    public enum PhysicsSteppingMethod
    {
        Default,
        Fixed,
        Adaptive,
    }

    public enum PinExperienceStatus
    {
        Success,
        Failure,
        AlreadyExists,
    }

    public enum PioneerSource
    {
        Roblox,
        DaveyBazooka,
        Oof,
        RobloxPioneerTest,
    }

    public enum PlaceContentPreference
    {
        None,
        All,
        MentionsAndReplies,
        Unknown,
    }

    public enum PlacePublishType
    {
        None,
        Publish,
        Save,
    }

    public enum Platform
    {
        Windows,
        OSX,
        IOS,
        Android,
        XBoxOne,
        PS4,
        PS3,
        XBox360,
        WiiU,
        NX,
        Ouya,
        AndroidTV,
        Chromecast,
        Linux,
        SteamOS,
        WebOS,
        DOS,
        BeOS,
        UWP,
        PS5,
        MetaOS,
        Web,
        None,
    }

    public enum PlaybackState
    {
        Begin,
        Delayed,
        Playing,
        Paused,
        Completed,
        Cancelled,
    }

    public enum PlayerActions
    {
        CharacterForward,
        CharacterBackward,
        CharacterLeft,
        CharacterRight,
        CharacterJump,
    }

    public enum PlayerCharacterDestroyBehavior
    {
        Default,
        Disabled,
        Enabled,
    }

    public enum PlayerChatType
    {
        All,
        Team,
        Whisper,
    }

    public enum PlayerDeviceTrustDecision
    {
        Accept,
        Reject,
    }

    public enum PlayerDeviceTrustLevel
    {
        Pending,
        Unknown,
        None,
        Standard,
        Full,
    }

    public enum PlayerExitReason
    {
        Unknown,
        PlatformKick,
        CreatorKick,
    }

    public enum PlayerPlatformActivationStatus
    {
        Unknown,
        New,
        Active,
        Lapsed,
        Reactivated,
    }

    public enum PlayerPlatformSpenderStatus
    {
        Unknown,
        Active,
        OtherPayer,
    }

    public enum PlayerPresence
    {
        Loading,
        Connected,
    }

    public enum PoseEasingDirection
    {
        In,
        Out,
        InOut,
    }

    public enum PoseEasingStyle
    {
        Linear,
        Constant,
        Elastic,
        Cubic,
        Bounce,
        CubicV2,
    }

    public enum PositionAlignmentMode
    {
        OneAttachment,
        TwoAttachment,
    }

    public enum PredictionMode
    {
        Automatic,
        On,
        Off,
    }

    public enum PredictionStatus
    {
        Authoritative,
        Predicted,
        None,
    }

    public enum PredictiveStreamingMode
    {
        Default,
        Enabled,
        Disabled,
    }

    public enum PreferredInput
    {
        KeyboardAndMouse,
        Gamepad,
        Touch,
        MicroGamepad,
    }

    public enum PreferredTextSize
    {
        Medium = 1,
        Large,
        Larger,
        Largest,
    }

    public enum PrimitiveType
    {
        Null,
        Ball,
        Cylinder,
        Block,
        Wedge,
        CornerWedge,
    }

    public enum PrivilegeType
    {
        Banned,
        Visitor = 10,
        Member = 128,
        Admin = 240,
        Owner = 255,
    }

    public enum ProductLocationRestriction
    {
        AvatarShop,
        AllowedGames,
        AllGames,
    }

    public enum ProductPurchaseChannel
    {
        InExperience = 1,
        ExperienceDetailsPage,
        AdReward,
        CommerceProduct,
    }

    public enum ProductPurchaseDecision
    {
        NotProcessedYet,
        PurchaseGranted,
    }

    public enum ProjectionType
    {
        Perspective,
        Orthographic,
    }

    public enum PromptAccountLinkResult
    {
        ExternalFlowStarted,
        InExperienceFlowClosed,
        DeviceIneligible,
        PlayerIneligible,
        ExperienceIneligible,
        Failed,
    }

    public enum PromptCreateAssetResult
    {
        Success = 1,
        PermissionDenied,
        Timeout,
        UploadFailed,
        NoUserInput,
        UnknownFailure,
        UGCValidationFailed,
        ModeratedName,
        PurchaseFailure,
        TokenInvalid,
    }

    public enum PromptCreateAvatarResult
    {
        Success = 1,
        PermissionDenied,
        Timeout,
        UploadFailed,
        NoUserInput,
        InvalidHumanoidDescription,
        UGCValidationFailed,
        ModeratedName,
        MaxOutfits,
        PurchaseFailure,
        UnknownFailure,
        TokenInvalid,
    }

    public enum PromptCreateOutfitResult
    {
        Success = 1,
        PartialSuccess,
        CreationFailure,
        PermissionDenied,
        Timeout,
        NoUserInput,
        UnknownFailure,
        UGCValidationFailed,
    }

    public enum PromptCreatePlatformContentResult
    {
        Success = 1,
        PermissionDenied,
        Timeout,
        UploadFailed,
        NoUserInput,
        UnknownFailure,
        UGCValidationFailed,
        ModeratedName,
        PurchaseFailure,
        TokenInvalid,
    }

    public enum PromptExperienceDetailsResult
    {
        PromptClosed,
        TeleportAttempted,
    }

    public enum PromptLinkSharingResult
    {
        Success = 1,
        PlayerLeft,
        InvalidLaunchData,
    }

    public enum PromptPublishAssetResult
    {
        Success = 1,
        PermissionDenied,
        Timeout,
        UploadFailed,
        NoUserInput,
        UnknownFailure,
    }

    public enum PropertyStatus
    {
        Ok,
        Warning,
        Error,
    }

    public enum ProximityPromptExclusivity
    {
        OnePerButton,
        OneGlobally,
        AlwaysShow,
    }

    public enum ProximityPromptInputType
    {
        Keyboard,
        Gamepad,
        Touch,
    }

    public enum ProximityPromptStyle
    {
        Default,
        Custom,
    }

    public enum PurchaseOption
    {
        TimedOption = 1,
        Permanent,
    }

    public enum QueueDecision
    {
        Commit,
        Defer,
    }

    public enum R15CollisionType
    {
        OuterBox,
        InnerBox,
    }

    public enum RaycastFilterType
    {
        Exclude,
        Include,
    }

    public enum ReadCapturesFromGalleryResult
    {
        Success,
        NeedPermission,
    }

    public enum ReceiptDecision
    {
        NotProcessedYet,
        Processed,
    }

    public enum ReceiptType
    {
        DeveloperProduct,
        RobuxTransferSender,
        RobuxTransferReceiver,
    }

    public enum RecommendationActionType
    {
        AddReaction,
        RemoveReaction,
        Share,
        Report,
        Comment,
        Play,
        Purchase,
    }

    public enum RecommendationDepartureIntent
    {
        Neutral,
        Positive,
        Negative,
    }

    public enum RecommendationImpressionType
    {
        View,
        NotViewable,
    }

    public enum RecommendationItemContentType
    {
        Static,
        Dynamic,
        Interactive,
    }

    public enum RecommendationItemVisibility
    {
        Private,
        Public,
    }

    public enum RecommendationPreferenceTargetType
    {
        User,
        Universe,
        CustomTag,
    }

    public enum RecommendationPreferenceType
    {
        AddFollow,
        RemoveFollow,
        AddMute,
        RemoveMute,
    }

    public enum RejectCharacterDeletions
    {
        Default,
        Disabled,
        Enabled,
    }

    public enum RenderFidelity
    {
        Automatic,
        Precise,
        Performance,
    }

    public enum RenderPriority
    {
        First,
        Input = 100,
        Camera = 200,
        Character = 300,
        Last = 2000,
    }

    public enum RenderingCacheOptimizationMode
    {
        Default,
        Disabled,
        Enabled,
    }

    public enum RenderingTestComparisonMethod
    {
        psnr,
        diff,
    }

    public enum ReplicateInstanceDestroySetting
    {
        Default,
        Disabled,
        Enabled,
    }

    public enum ReplicationMode
    {
        Automatic,
        Low,
        Medium,
        High,
    }

    public enum ResamplerMode
    {
        Default,
        Pixelated,
    }

    public enum ReservedHighlightId
    {
        Standard,
        Active = 131072,
        Hover = 262144,
        Selection = 524288,
        NegatedPart = 1048576,
    }

    public enum RestPose
    {
        Default,
        RotationsReset,
        Custom,
    }

    public enum ReturnKeyType
    {
        Default,
        Done,
        Go,
        Next,
        Search,
        Send,
    }

    public enum ReverbType
    {
        NoReverb,
        GenericReverb,
        PaddedCell,
        Room,
        Bathroom,
        LivingRoom,
        StoneRoom,
        Auditorium,
        ConcertHall,
        Cave,
        Arena,
        Hangar,
        CarpettedHallway,
        Hallway,
        StoneCorridor,
        Alley,
        Forest,
        City,
        Mountains,
        Quarry,
        Plain,
        ParkingLot,
        SewerPipe,
        UnderWater,
    }

    public enum ReviewableContentState
    {
        Pending,
        Completed,
        Failed,
    }

    public enum RibbonTool
    {
        Select,
        Scale,
        Rotate,
        Move,
        Transform,
        ColorPicker,
        MaterialPicker,
        Group,
        Ungroup,
        None,
        PivotEditor,
    }

    public enum RigLabel
    {
        Invalid,
        Root = 2,
        LeftHip,
        LeftKnee,
        LeftAnkle,
        RightHip = 7,
        RightKnee,
        RightAnkle,
        Waist = 11,
        LeftShoulder,
        LeftElbow,
        LeftWrist,
        RightShoulder = 16,
        RightElbow,
        RightWrist,
        Neck = 20,
        Spine = 23,
        Chest,
        HeadBase,
        LeftClavicle,
        RightClavicle,
        LeftToeBase,
        RightToeBase,
        Thumb1,
        Thumb2,
        Thumb3,
        Index1,
        Index2,
        Index3,
        Middle1,
        Middle2,
        Middle3,
        Ring1,
        Ring2,
        Ring3,
        Pinky1,
        Pinky2,
        Pinky3,
    }

    public enum RigScale
    {
        Default,
        Rthro,
        RthroNarrow,
    }

    public enum RigType
    {
        R15,
        CustomHumanoid,
        Custom,
        None,
    }

    public enum RobuxTransferEligibility
    {
        Unknown,
        Eligible,
        SenderNotEligible,
        ReceiverNotEligible,
    }

    public enum RollOffMode
    {
        Inverse,
        Linear,
        LinearSquare,
        InverseTapered,
    }

    public enum RolloutState
    {
        Default,
        Disabled,
        Enabled,
    }

    public enum RotationOrder
    {
        XYZ,
        XZY,
        YZX,
        YXZ,
        ZXY,
        ZYX,
    }

    public enum RotationType
    {
        MovementRelative,
        CameraRelative,
    }

    public enum RsvpStatus
    {
        None,
        Going,
        NotGoing,
    }

    public enum RtlTextSupport
    {
        Default,
        Disabled,
        Enabled,
    }

    public enum RunContext
    {
        Legacy,
        Server,
        Client,
        Plugin,
    }

    public enum RunState
    {
        Stopped,
        Running,
        Paused,
    }

    public enum RuntimeUndoBehavior
    {
        Aggregate,
        Snapshot,
        Hybrid,
    }

    public enum SafeAreaCompatibility
    {
        None,
        FullscreenExtension,
    }

    public enum SalesTypeFilter
    {
        All = 1,
        Collectibles,
        Premium,
        TimedOptions,
    }

    public enum SandboxedInstanceMode
    {
        Default,
        Experimental,
    }

    public enum SaveAvatarThumbnailCustomizationFailure
    {
        BadThumbnailType = 1,
        BadYRotDeg,
        BadFieldOfViewDeg,
        BadDistanceScale,
        Other,
        Throttled,
    }

    public enum SaveFilter
    {
        SaveWorld,
        SaveGame,
        SaveAll,
    }

    public enum SavedQualitySetting
    {
        Automatic,
        QualityLevel1,
        QualityLevel2,
        QualityLevel3,
        QualityLevel4,
        QualityLevel5,
        QualityLevel6,
        QualityLevel7,
        QualityLevel8,
        QualityLevel9,
        QualityLevel10,
    }

    public enum ScaleType
    {
        Stretch,
        Slice,
        Tile,
        Fit,
        Crop,
    }

    public enum ScopeCheckResult
    {
        ConsentAccepted,
        InvalidScopes,
        Timeout,
        NoUserInput,
        BackendError,
        UnexpectedError,
        InvalidArgument,
        ConsentDenied,
    }

    public enum ScreenInsets
    {
        None,
        DeviceSafeInsets,
        CoreUISafeInsets,
        TopbarSafeInsets,
    }

    public enum ScreenOrientation
    {
        LandscapeLeft,
        LandscapeRight,
        LandscapeSensor,
        Portrait,
        Sensor,
    }

    public enum ScreenshotCaptureResult
    {
        Success,
        OtherError,
        NoDeviceSupport,
        NoSpaceOnDevice,
    }

    public enum ScriptScannerUpdateType
    {
        Init,
        Added,
        Removed,
    }

    public enum ScriptStoppedReason
    {
        Breakpoint,
        Exception,
        Pause,
        Step,
        Entry,
    }

    public enum ScriptVariableScope
    {
        Local,
        Upvalue,
        Global,
    }

    public enum ScrollBarInset
    {
        None,
        ScrollBar,
        Always,
    }

    public enum ScrollState
    {
        Idle,
        Scrolling,
    }

    public enum ScrollingDirection
    {
        X = 1,
        Y,
        XY = 4,
    }

    public enum SecurityCapability
    {
        RunClientScript,
        RunServerScript,
        AccessOutsideWrite,
        AssetRequire,
        LoadString,
        ScriptGlobals,
        CreateInstances,
        Basic,
        Audio,
        DataStore,
        Network,
        Physics,
        UI,
        CSG,
        Chat,
        Animation,
        Avatar,
        Input,
        Environment,
        RemoteEvent,
        LegacySound,
        Players,
        CapabilityControl,
        Plugin,
        LocalUser,
        WritePlayer,
        RobloxScript,
        RobloxEngine,
        Unassigned,
        InternalTest,
        PluginOrOpenCloud,
        Assistant,
        RemoteCommand,
        AssetRead,
        AssetManagement,
        DynamicGeneration,
        PlatformAvatarEditing,
        AssetCreateUpdate,
        Capture,
        SensitiveInput,
        Monetization,
        LoadOwnedAsset,
        Social,
        ServerCommunication,
        Logging,
        PromptExternalPurchase,
        Groups,
        Teleport,
        Consequences,
        Material,
        AvatarBehavior,
        AvatarAppearance,
        LoadUnownedAsset,
    }

    public enum SelectionBehavior
    {
        Escape,
        Stop,
    }

    public enum SelectionRenderMode
    {
        Outlines,
        BoundingBoxes,
        Both,
    }

    public enum SelfViewPosition
    {
        LastPosition,
        TopLeft,
        TopRight,
        BottomLeft,
        BottomRight,
    }

    public enum SensorMode
    {
        Floor,
        Ladder,
        ClassicFloor,
        ClassicLadder,
    }

    public enum SensorUpdateType
    {
        OnRead,
        Manual,
    }

    public enum SerializationFormat
    {
        Binary,
        Json,
        Luau,
    }

    public enum ServerLiveEditingMode
    {
        Uninitialized,
        Enabled,
        Disabled,
    }

    public enum ShowAdResult
    {
        ShowCompleted = 1,
        AdNotReady,
        AdAlreadyShowing,
        InternalError,
        ShowInterrupted,
        InsufficientMemory,
    }

    public enum SignalBehavior
    {
        Default,
        Immediate,
        Deferred,
        AncestryDeferred,
    }

    public enum SimulationMode
    {
        Default,
        Enabled,
        Disabled,
    }

    public enum SizeConstraint
    {
        RelativeXY,
        RelativeXX,
        RelativeYY,
    }

    public enum SlimEligibilityProblemType
    {
        Unknown,
        PartNotAnchored,
        HasHumanoid,
        CsgMissingAssetId,
        AncestorIsSlimEnabled,
    }

    public enum SlimTintMode
    {
        None,
        LevelOfDetail,
        Meshes,
        MeshResourcePtr,
        ContentId,
        DataModelState,
        TranscoderStatus,
    }

    public enum SlimTranscoderStatus
    {
        Unknown,
        Transcoding,
        Succeeded,
        Failed,
    }

    public enum SlimViewContext
    {
        Player,
        Editor,
        ImGui,
    }

    public enum SolverConvergenceMetricType
    {
        IterationBased,
        AlgorithmAgnostic,
    }

    public enum SolverConvergenceVisualizationMode
    {
        Disabled,
        PerIsland,
        PerEdge,
    }

    public enum SortDirection
    {
        Ascending,
        Descending,
    }

    public enum SortOrder
    {
        Name,
        Custom,
        LayoutOrder,
    }

    public enum SpecialKey
    {
        Insert,
        Home,
        End,
        PageUp,
        PageDown,
        ChatHotkey,
    }

    public enum StartCorner
    {
        TopLeft,
        TopRight,
        BottomLeft,
        BottomRight,
    }

    public enum StateObjectFieldType
    {
        Boolean,
        CFrame,
        Color3,
        Float,
        Instance,
        Random,
        Vector2,
        Vector3,
        INVALID,
    }

    public enum StateReferenceFrame
    {
        CurrentState,
        PreviousState,
        LastObservedState,
    }

    public enum Status
    {
        Poison,
        Confusion,
    }

    public enum StepFrequency
    {
        Hz60,
        Hz30,
        Hz15,
        Hz10,
        Hz5,
        Hz1,
    }

    public enum StreamOutBehavior
    {
        Default,
        LowMemory,
        Opportunistic,
    }

    public enum StreamingIntegrityMode
    {
        Default,
        Disabled,
        MinimumRadiusPause,
        PauseOutsideLoadedArea,
    }

    public enum StreamingPauseMode
    {
        Default,
        Disabled,
        ClientPhysicsPause,
    }

    public enum StrokeSizingMode
    {
        FixedSize,
        ScaledSize,
    }

    public enum StudioAction
    {
        Undo,
        Redo,
        SelectAll,
        DeleteSelected,
        DuplicateSelection,
        ClearSelection,
        ZoomExtents,
        Copy = 61,
        Cut,
        Paste,
    }

    public enum StudioCaptureScreenshotFormat
    {
        RGBA8,
        PNG,
    }

    public enum StudioCloseMode
    {
        None,
        CloseStudio,
        CloseDoc,
        LogOut,
    }

    public enum StudioDataModelType
    {
        Edit,
        PlayClient,
        PlayServer,
        Standalone,
        None,
    }

    public enum StudioPlaceUpdateFailureReason
    {
        Other,
        TeamCreateConflict,
    }

    public enum Style
    {
        AlternatingSupports,
        BridgeStyleSupports,
        NoSupports,
    }

    public enum SubscriptionExpirationReason
    {
        ProductInactive,
        ProductDeleted,
        SubscriberCancelled,
        SubscriberRefunded,
        Lapsed,
    }

    public enum SubscriptionPaymentStatus
    {
        Paid,
        Refunded,
    }

    public enum SubscriptionPeriod
    {
        Month,
    }

    public enum SubscriptionState
    {
        NeverSubscribed,
        SubscribedWillRenew,
        SubscribedWillNotRenew,
        SubscribedRenewalPaymentPending,
        Expired,
    }

    public enum SurfaceConstraint
    {
        None,
        Hinge,
        SteppingMotor,
        Motor,
    }

    public enum SurfaceGuiShape
    {
        Flat,
        CurvedHorizontally,
    }

    public enum SurfaceGuiSizingMode
    {
        FixedSize,
        PixelsPerStud,
    }

    public enum SurfaceType
    {
        Smooth,
        Glue,
        Weld,
        Studs,
        Inlet,
        Universal,
        Hinge,
        Motor,
        SteppingMotor,
        SmoothNoOutlines = 10,
    }

    public enum SwipeDirection
    {
        Right,
        Left,
        Up,
        Down,
        None,
    }

    public enum SyncConflictResolution
    {
        Abort,
        KeepStudio,
        KeepDisk,
    }

    public enum SystemThemeValue
    {
        error,
        light,
        dark,
        systemLight,
        systemDark,
    }

    public enum TableMajorAxis
    {
        RowMajor,
        ColumnMajor,
    }

    public enum TeamCreateErrorState
    {
        PlaceSizeTooLarge,
        PlaceSizeApproachingLimit,
        PlaceUploadFailing,
        NoError,
    }

    public enum Technology
    {
        Legacy,
        Voxel,
        Compatibility,
        ShadowMap,
        Future,
        Unified,
    }

    public enum TelemetryBackend
    {
        UNSPECIFIED,
        EventIngest,
        Points,
        Teletune,
        EphemeralCounter,
        EphemeralStat,
        Counter,
        Stat,
    }

    public enum TelemetryStandardizedField
    {
        AddDatacenterId,
        AddPlaceId,
        AddUniverseId,
        AddPlaceInstanceId,
        AddPlaySessionId,
        AddCurrentContextName,
        AddOsInfo,
        AddArchitectureInfo,
        AddCpuInfo,
        AddMemoryInfo,
        AddSessionInfo,
    }

    public enum TeleportMethod
    {
        TeleportToSpawnByName,
        TeleportToPlaceInstance,
        TeleportToPrivateServer,
        TeleportPartyAsync,
        TeleportToVIPServer,
        TeleportToInstanceBack,
        TeleportUnknown,
        Teleport,
        TeleportSwitchServer,
    }

    public enum TeleportResult
    {
        Success,
        Failure,
        GameNotFound,
        GameEnded,
        GameFull,
        Unauthorized,
        Flooded,
        IsTeleporting,
    }

    public enum TeleportState
    {
        RequestedFromServer,
        Started,
        WaitingForServer,
        Failed,
        InProgress,
    }

    public enum TeleportType
    {
        ToPlace,
        ToInstance,
        ToReservedServer,
        ToVIPServer,
        ToInstanceBack,
    }

    public enum TerrainAcquisitionMethod
    {
        None,
        Legacy,
        Template,
        Generate,
        Import,
        Convert,
        EditAddTool,
        EditSeaLevelTool,
        EditReplaceTool,
        RegionFillTool,
        RegionPasteTool,
        Other,
    }

    public enum TerrainFace
    {
        Top,
        Side,
        Bottom,
    }

    public enum TerrainLiquidMergeOperation
    {
        None,
        Source,
        Union,
        Difference,
        Intersect,
    }

    public enum TerrainSolidMergeOperation
    {
        None,
        Paint,
        Source,
        Union,
        Dig,
        Difference,
        Intersect,
        Cut,
        Place,
    }

    public enum TestCaseStatus
    {
        Pass,
        Fail,
        TimedOut,
        Skipped,
        Cancelled,
        Unsupported,
    }

    public enum TestRunStatus
    {
        Pass,
        Fail,
        NoTests,
        Skipped,
    }

    public enum TextChannelDisplayMode
    {
        AllTextChannels,
        DefaultTextChannels,
    }

    public enum TextChatCommandMatchMode
    {
        StartsWith,
        Exact,
        WholeWord,
    }

    public enum TextChatMessageStatus
    {
        Unknown = 1,
        Success,
        Sending,
        TextFilterFailed,
        Floodchecked,
        InvalidPrivacySettings,
        InvalidTextChannelPermissions,
        MessageTooLong,
        ModerationTimeout,
    }

    public enum TextDirection
    {
        Auto,
        LeftToRight,
        RightToLeft,
    }

    public enum TextFilterContext
    {
        PublicChat = 1,
        PrivateChat,
    }

    public enum TextInputType
    {
        Default,
        NoSuggestions,
        Number,
        Email,
        Phone,
        Password,
        PasswordShown,
        Username,
        OneTimePassword,
        NewPassword,
        NewPasswordShown,
        AlphanumericCode,
    }

    public enum TextTruncate
    {
        None,
        AtEnd,
        SplitWord,
    }

    public enum TextXAlignment
    {
        Left,
        Right,
        Center,
    }

    public enum TextYAlignment
    {
        Top,
        Center,
        Bottom,
    }

    public enum TextureMode
    {
        Stretch,
        Wrap,
        Static,
    }

    public enum TextureQueryType
    {
        NonHumanoid,
        NonHumanoidOrphaned,
        Humanoid,
        HumanoidOrphaned,
    }

    public enum ThreadPoolConfig
    {
        Auto,
        Threads1,
        Threads2,
        Threads3,
        Threads4,
        Threads8 = 8,
        Threads16 = 16,
        PerCore1 = 101,
        PerCore2,
        PerCore3,
        PerCore4,
    }

    public enum ThrottlingPriority
    {
        Default,
        ElevatedOnServer,
        Extreme,
    }

    public enum ThumbnailSize
    {
        Size48x48,
        Size180x180,
        Size420x420,
        Size60x60,
        Size100x100,
        Size150x150,
        Size352x352,
    }

    public enum ThumbnailType
    {
        HeadShot,
        AvatarBust,
        AvatarThumbnail,
    }

    public enum TickCountSampleMethod
    {
        Fast,
        Benchmark,
        Precise,
    }

    public enum TitleBarControlsPosition
    {
        Unknown,
        Left,
        Right,
    }

    public enum TitleBarMode
    {
        Native,
        Custom,
    }

    public enum TonemapperPreset
    {
        Default,
        Retro,
    }

    public enum TopBottom
    {
        Top,
        Center,
        Bottom,
    }

    public enum TouchCameraMovementMode
    {
        Default,
        Classic,
        Follow,
        Orbital,
    }

    public enum TouchMovementMode
    {
        Default,
        Thumbstick,
        DPad,
        Thumbpad,
        ClickToMove,
        DynamicThumbstick,
    }

    public enum TrackerError
    {
        Ok,
        NoService,
        InitFailed,
        NoVideo,
        VideoError,
        VideoNoPermission,
        VideoUnsupported,
        NoAudio,
        AudioError,
        AudioNoPermission,
        UnsupportedDevice,
    }

    public enum TrackerExtrapolationFlagMode
    {
        ForceDisabled,
        ExtrapolateFacsAndPose,
        ExtrapolateFacsOnly,
        Auto,
    }

    public enum TrackerFaceTrackingStatus
    {
        FaceTrackingSuccess,
        FaceTrackingNoFaceFound,
        FaceTrackingUnknown,
        FaceTrackingLost,
        FaceTrackingHasTrackingError,
        FaceTrackingIsOccluded,
        FaceTrackingUninitialized,
    }

    public enum TrackerLodFlagMode
    {
        ForceFalse,
        ForceTrue,
        Auto,
    }

    public enum TrackerLodValueMode
    {
        Force0,
        Force1,
        Auto,
    }

    public enum TrackerMode
    {
        None,
        Audio,
        Video,
        AudioVideo,
    }

    public enum TrackerPromptEvent
    {
        LODCameraRecommendDisable,
    }

    public enum TrackerType
    {
        None,
        Face,
        UpperBody,
    }

    public enum TriStateBoolean
    {
        Unknown,
        True,
        False,
    }

    public enum TweenStatus
    {
        Canceled,
        Completed,
    }

    public enum UIBlurStrength
    {
        Light,
        Medium,
        Heavy,
    }

    public enum UICaptureMode
    {
        All,
        None,
    }

    public enum UIDragDetectorBoundingBehavior
    {
        Automatic,
        EntireObject,
        HitPoint,
    }

    public enum UIDragDetectorDragRelativity
    {
        Absolute,
        Relative,
    }

    public enum UIDragDetectorDragSpace
    {
        Parent,
        LayerCollector,
        Reference,
    }

    public enum UIDragDetectorDragStyle
    {
        TranslatePlane,
        TranslateLine,
        Rotate,
        Scriptable,
    }

    public enum UIDragDetectorResponseStyle
    {
        Offset,
        Scale,
        CustomOffset,
        CustomScale,
    }

    public enum UIDragSpeedAxisMapping
    {
        XY,
        XX,
        YY,
    }

    public enum UIFlexAlignment
    {
        None,
        Fill,
        SpaceAround,
        SpaceBetween,
        SpaceEvenly,
    }

    public enum UIFlexMode
    {
        None,
        Grow,
        Shrink,
        Fill,
        Custom,
    }

    public enum UIInteractionMode
    {
        AllowUserChoice,
        FocusSelection,
        VirtualCursor,
    }

    public enum UiMessageType
    {
        UiMessageError,
        UiMessageInfo,
    }

    public enum UpdateState
    {
        UpdateNotAvailable,
        UpdateAvailable,
        UpdateInProgress,
        UpdateReady,
        UpdateFailed,
    }

    public enum UploadCaptureResult
    {
        Success,
        NeedPermission,
        CaptureModerated,
        CaptureNotInGallery,
        IneligibleCapture,
        UploadQuotaReached,
        UploadPending,
        UploadFailed,
    }

    public enum UsageContext
    {
        Default,
        Preview,
    }

    public enum UserAcquisitionSource
    {
        Unknown,
        PendingAttribution,
        HomeRecommendation,
        ContinueToPlay,
        Curation,
        Friends,
        Search,
        Teleport,
        Ads,
        HomeOther,
        Other,
    }

    public enum UserCFrame
    {
        Head,
        LeftHand,
        RightHand,
        Floor,
    }

    public enum UserIdMode
    {
        Invalid,
        Global,
        Domain,
    }

    public enum UserInputState
    {
        Begin,
        Change,
        End,
        Cancel,
        None,
    }

    public enum UserInputType
    {
        MouseButton1,
        MouseButton2,
        MouseButton3,
        MouseWheel,
        MouseMovement,
        Touch = 7,
        Keyboard,
        Focus,
        Accelerometer,
        Gyro,
        Gamepad1,
        Gamepad2,
        Gamepad3,
        Gamepad4,
        Gamepad5,
        Gamepad6,
        Gamepad7,
        Gamepad8,
        TextInput,
        InputMethod,
        None,
    }

    public enum UserNewReturningStatus
    {
        Unknown,
        New,
        Returning,
    }

    public enum UserReturnStatus
    {
        Unknown,
        New,
        Returning,
    }

    public enum VRComfortSetting
    {
        Comfort,
        Normal,
        Expert,
        Custom,
    }

    public enum VRControllerModelMode
    {
        Disabled,
        Transparent,
    }

    public enum VRDeviceType
    {
        Unknown,
        OculusRift,
        HTCVive,
        ValveIndex,
        OculusQuest,
    }

    public enum VRLaserPointerMode
    {
        Disabled,
        Pointer,
        DualPointer,
    }

    public enum VRPresentationMode
    {
        Stereo,
        Flat,
    }

    public enum VRSafetyBubbleMode
    {
        NoOne,
        OnlyFriends,
        Anyone,
    }

    public enum VRScaling
    {
        World,
        Off,
    }

    public enum VRSessionState
    {
        Undefined,
        Idle,
        Visible,
        Focused,
        Stopping,
    }

    public enum VRTouchpad
    {
        Left,
        Right,
    }

    public enum VRTouchpadMode
    {
        Touch,
        VirtualThumbstick,
        ABXY,
    }

    public enum VelocityConstraintMode
    {
        Line,
        Plane,
        Vector,
    }

    public enum VerifiedLevel
    {
        Low,
        High,
    }

    public enum VerticalAlignment
    {
        Center,
        Top,
        Bottom,
    }

    public enum VerticalScrollBarPosition
    {
        Right,
        Left,
    }

    public enum VibrationMotor
    {
        Large,
        Small,
        LeftTrigger,
        RightTrigger,
        LeftHand,
        RightHand,
    }

    public enum VideoCaptureResult
    {
        Success,
        OtherError,
        ScreenSizeChanged,
        TimeLimitReached,
    }

    public enum VideoCaptureStartedResult
    {
        Success,
        OtherError,
        CapturingAlready,
        NoDeviceSupport,
        NoSpaceOnDevice,
    }

    public enum VideoDeviceCaptureQuality
    {
        Default,
        Low,
        Medium,
        High,
    }

    public enum VideoError
    {
        Ok,
        Eof,
        EAgain,
        BadParameter,
        AllocFailed,
        CodecInitFailed,
        CodecCloseFailed,
        DecodeFailed,
        ParsingFailed,
        Unsupported,
        Generic,
        DownloadFailed,
        StreamNotFound,
        EncodeFailed,
        CreateFailed,
        NoPermission,
        NoService,
        ReleaseFailed,
        Unknown,
    }

    public enum VideoSampleSize
    {
        Small,
        Medium,
        Large,
        Full,
    }

    public enum VirtualCursorMode
    {
        Default,
        Disabled,
        Enabled,
    }

    public enum VirtualFileAccessMode
    {
        Read,
        ReadWrite,
    }

    public enum VoiceChatDistanceAttenuationType
    {
        Inverse,
        Legacy,
    }

    public enum VoiceChatState
    {
        Idle,
        Joining,
        JoiningRetry,
        Joined,
        Leaving,
        Ended,
        Failed,
    }

    public enum VoiceClientLeaveReasons
    {
        Unknown,
        ClientNetworkDisconnected,
        PlayerLeft,
        ClientShutdown,
        PublishFailed,
        RejoinReceived,
        VoiceReboot,
        ImguiDebugLeave,
        LuaInitiated,
    }

    public enum VoiceControlPath
    {
        Publish,
        Subscribe,
        Join,
    }

    public enum VoiceRccReconnectReason
    {
        Unknown,
        Migration,
        CloseRoom,
        FAEUpdate,
        BlockListChanged,
    }

    public enum VolumetricAudio
    {
        Disabled,
        Automatic,
        Enabled,
    }

    public enum WaterDirection
    {
        NegX,
        X,
        NegY,
        Y,
        NegZ,
        Z,
    }

    public enum WaterForce
    {
        None,
        Small,
        Medium,
        Strong,
        Max,
    }

    public enum WebSocketState
    {
        Connecting,
        Open,
        Closing,
        Closed,
    }

    public enum WebStreamClientState
    {
        Connecting,
        Open,
        Error,
        Closed,
    }

    public enum WebStreamClientType
    {
        SSE,
        RawStream,
        WebSocket,
    }

    public enum WeldConstraintPreserve
    {
        All,
        None,
        Touching,
    }

    public enum WhenUserFirstPlayed
    {
        Unknown,
        Days0To30,
        Days31To90,
        Days91To180,
        Days181To365,
        Days366Plus,
    }

    public enum WhisperChatPrivacyMode
    {
        AllUsers,
        NoOne,
    }

    public enum WindSoundProfile
    {
        Turbulence,
        Whistle,
        Foliage,
    }

    public enum WindowFullscreenMethod
    {
        OsWindowControl,
        KeyboardShortcut,
        InGameMenu,
        TitleBar,
        Programmatic,
    }

    public enum WindowState
    {
        Normal,
        Minimized,
        Maximized,
    }

    public enum WrapLayerAutoSkin
    {
        Disabled,
        EnabledPreserve,
        EnabledOverride,
    }

    public enum WrapLayerDebugMode
    {
        None,
        BoundCage,
        LayerCage,
        BoundCageAndLinks,
        Reference,
        Rbf,
        OuterCage,
        ReferenceMeshAfterMorph,
        HSROuterDetail,
        HSROuter,
        HSRInner,
        HSRInnerReverse,
        LayerCageFittedToBase,
        LayerCageFittedToPrev,
        PreWrapDeformerOuterCage,
        SkinningTransfer,
    }

    public enum WrapTargetDebugMode
    {
        None,
        TargetCageOriginal,
        TargetCageCompressed,
        TargetCageInterface,
        TargetLayerCageOriginal,
        TargetLayerCageCompressed,
        TargetLayerInterface,
        Rbf,
        OuterCageDetail,
        PreWrapDeformerCage,
    }

    public enum ZIndexBehavior
    {
        Global,
        Sibling,
    }
}
