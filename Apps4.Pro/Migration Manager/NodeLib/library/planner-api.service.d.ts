import { PlannerTokenService } from './planner-token-service';
import { TaskWrapper, Comment } from './models/model';
import { AppState } from './appstate';
export declare class PlanApiService {
    private appState;
    plannerTokenService: PlannerTokenService;
    constructor(appState: AppState);
    RegisterLicense(data: any): Promise<unknown>;
    saveSubscriptionData(data: any, token: any): Promise<unknown>;
    getSubscriptionData(token: any): Promise<any>;
    GetApps4ProUserCode(mailId: any): Promise<unknown>;
    private handleError;
    plannerApiRequestHandling(reqType: string, apiUrl: string, fun_name: any, data?: any, _headers?: any): Promise<any>;
    getRequestVerificationTokenThroughPlannerDomain(): Promise<string>;
    TestPlannerConnection(): Promise<any>;
    private waitForPlannerApiToken;
    private _sleep;
    CreateGroupConversationThread(data: any): Promise<any>;
    PostReplyInGroupConversationThread(data: any): Promise<any>;
    UpdateTask(data: any): Promise<TaskWrapper>;
    getTaskInfo(taskId: any): Promise<any>;
    GetConversationThreadPosts(groupId: string, conversationThreadId: string): Promise<Comment[]>;
    getRequest(apiUrl: string, _headers: any, data: any, fun_name: any): Promise<any>;
    postRequest(apiUrl: string, data: any, _headers: any, fun_name: any): Promise<any>;
    patchRequest(apiUrl: string, data: any, _headers: any, fun_name: any): Promise<unknown>;
    putRequest(apiUrl: string, data: any, _headers: any, fun_name: any): Promise<unknown>;
    deleteRequest(apiUrl: string, _headers: any): Promise<any>;
}
