/**
 * ================================================================
 * Yammer (Viva Engage) → Microsoft Graph Community Conversation
 * Article Message Migration Function
 * ================================================================
 *
 * Converts a Yammer source API v1 "article" message into a Microsoft
 * Graph  employeeExperience/conversations  payload so the target
 * community conversation renders with the SAME formatting as the
 * source Yammer community conversation.
 *
 * Preserved formatting:
 *   ✅ Section headings          → <b>
 *   ✅ Horizontal dividers       → <hr />
 *   ✅ Bullet lists              → <ul><li>
 *   ✅ Numbered lists            → <ol><li>
 *   ✅ Hyperlinks                → <a href="">
 *   ✅ Inline images             → <attachment id="">
 *   ✅ Line breaks / spacing     → <br> / <p>
 *   ✅ Emojis                    → passed through as-is
 *
 * Known limitation:
 *   ⚠️  The Yammer REST API v1 does NOT return inline bold / italic
 *       markers in body.parsed, body.plain, or body.rich.  Therefore
 *       inline bold / italic WITHIN paragraphs cannot be recovered.
 *       Only structural formatting is converted.
 * ================================================================
 */
export interface YammerMessage {
    id: number;
    sender_id: number;
    title: string;
    message_type: string;
    created_at: string;
    body: {
        urls: string[];
        parsed: string;
        plain: string;
        rich: string;
    };
    attachments: YammerAttachment[];
    liked_by: {
        count: number;
    };
    thread_id: number;
    network_id: number;
    group_id: number;
    [key: string]: any;
}
export interface YammerAttachment {
    id: number;
    type: string;
    name: string;
    content_type?: string;
    content_class?: string;
    real_type?: string;
    fake_ogo_ymodule?: boolean;
    web_url?: string;
    image?: {
        url: string;
        size: number;
        thumbnail_url: string;
    };
    [key: string]: any;
}
export interface GraphImageAttachment {
    id: string;
    contentType: "imageFile";
    contentId: string;
}
export interface GraphMention {
    id: number;
    mentionText: string;
    mentioned: {
        user: {
            id: string;
        };
    };
}
export interface GraphConversationPayload {
    "@odata.type": "#microsoft.graph.communityEngagementConversation";
    "community@odata.bind": string;
    starter: {
        "@odata.type": "#microsoft.graph.engagementConversationArticleMessage";
        createdDateTime: string;
        creationMode: "migration";
        from: {
            user: {
                id: string;
            };
        };
        body: {
            contentType: "html";
            content: string;
        };
        title: string;
        attachments: GraphImageAttachment[];
        mentions?: GraphMention[];
    };
}
export interface MigrationConfig {
    /** Encoded community ID for the Graph odata.bind URL */
    communityId: string;
    /** Azure AD object-id (GUID) of the message sender */
    senderAadId: string;
    /** Graph API base URL – defaults to beta endpoint */
    graphBaseUrl?: string;
}
/**
 * Converts a full Yammer source API article message into the
 * Microsoft Graph communityEngagementConversation payload.
 *
 * Usage:
 * ```ts
 * const payload = migrateYammerArticleToGraph(yammerMsg, {
 *   communityId: "eyJfdHlwZSI6Ikdyb3VwIiwiaWQiOiIxMjM0NTY3ODkwIn0",
 *   senderAadId: "20ab5357-c211-4715-bc0c-1be7cc00876c",
 * });
 * // POST to /employeeExperience/conversations
 * // Header: Idempotency-Key: <unique-guid>
 * ```
 */
export declare function migrateYammerArticleToGraph(source: YammerMessage, config: MigrationConfig): GraphConversationPayload;
/**
 * Converts a Yammer reply message into a Graph API reply payload.
 * Replies use `engagementConversationReplyMessage` type.
 */
export interface GraphReplyPayload {
    "@odata.type": "#microsoft.graph.engagementConversationReplyMessage";
    createdDateTime: string;
    creationMode: "migration";
    from: {
        user: {
            id: string;
        };
    };
    body: {
        contentType: "html";
        content: string;
    };
    attachments: GraphImageAttachment[];
    mentions?: GraphMention[];
}
export declare function migrateYammerReplyToGraph(source: YammerMessage, senderAadId: string): GraphReplyPayload;
