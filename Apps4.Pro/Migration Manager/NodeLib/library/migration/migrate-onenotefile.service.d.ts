import { GraphApi } from '../graph-api';
import { KeyedCollection } from '../utils/KeyedCollection';
import { AppState } from '../appstate';
import { TMSettings } from '../tm.settings';
export declare class MigrateUserOneNoteFile {
    private migrationGraphApi;
    private appState;
    sourceOnenote: any;
    teamOnenotes: any[];
    onenotedetails: any[];
    actionMsg: string;
    statuscode: any;
    sourceUserId: any;
    targetUserId: any;
    SourceTokenName: string;
    TargetTokenName: string;
    SourceOneDriveToken: string;
    TargetOneDriveToken: string;
    SourceGraphToken: string;
    TargetGraphToken: string;
    channelFilesFolder: KeyedCollection<any[]>;
    tmSettings: TMSettings;
    constructor(migrationGraphApi: GraphApi, appState: AppState);
    MigrateUserOneNoteFile(data: any, migrationResult: any, oneNoteFile: any, actionMsg?: any): Promise<any>;
    CopyOneNoteFile(data: any, srcnote: any, migrationResult: any, oneNoteFile?: any): Promise<void>;
    getNoteDriveId(data: any, srcnote: any, action?: any): Promise<any>;
    getOldNoteDetails(sourcechnlnote: any): Promise<{
        NoteBookName: string;
        section: any[];
        PageContent: any[];
    }>;
    getOldSectionPages(section: any, oldnotebook: any): Promise<any>;
    addPermission(ods: any, srcfile: any, uploObj: any, migrationResult: any): Promise<void>;
    addFilePermission(ods: any, uploObj: any, perm: any, trgtPerm: any, value: any, migrationResult: any): Promise<void>;
    resolveContent(content: any): Promise<any>;
    uploadContents(response: any, fileName: any, tokenkey: any): Promise<any>;
    createOneNote(data: any, noteDetail: any, copynote: any, migrationResult: any, newNote?: any): Promise<{
        notebook: string;
        section: any[];
        pageContent: any[];
        isoldNote: boolean;
    }>;
    createSection(content: any, result: any, newnotebook: any, migrationResult?: any, secMsg?: any): Promise<any>;
    checkTargetSection(content: any): Promise<any>;
    createPage(addSection: any, newnotebook: any, content: any, details: any, secMsg?: any): Promise<void>;
    updatePageContent(newPageContent: any, imageValue: any, pageDetails?: any, secPagMsg?: any): Promise<void>;
    resolveImgContent(oldPage: any, newPageContent: any): Promise<any[]>;
    getBase64FromBlob(response: any): Promise<any>;
}
