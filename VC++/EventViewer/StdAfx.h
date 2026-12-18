/****************************************************************************/
/* SftDate/OCX 2.0 - ActiveX Date and Calendar Controls                     */
/* Copyright (C) 2026  Softel vdm, Inc. All Rights Reserved.                */
/****************************************************************************/

#include <afxwin.h>         // MFC core and standard components
#include <afxext.h>         // MFC extensions
#include <afxdisp.h>        // MFC Automation classes
#include <afxcmn.h>         // MFC common controls

#include "SftDarkMode.h"    // Dark mode support (declarations)

#pragma warning(disable : 4192)   // automatically excluding 'Ixxx' while importing type library 'stdole2.tlb'
#ifdef _WIN64
#import <SftDate_x64_U_20.ocx> rename_namespace("SftDateNameSpace") rename("LoadImage", "LoadImageSftDate")
#else
#import <SftDate_IX86_U_20.ocx> rename_namespace("SftDateNameSpace") rename("LoadImage", "LoadImageSftDate")
#endif
#pragma comment(lib, "comsuppw.lib")
#pragma warning(default : 4192)

using namespace SftDateNameSpace;
