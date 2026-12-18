/****************************************************************************/
/* SftDate/OCX 2.0 - ActiveX Date and Calendar Controls                     */
/* Copyright (C) 2026  Softel vdm, Inc. All Rights Reserved.                */
/****************************************************************************/

#ifndef __AFXWIN_H__
    #error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"       // main symbols

/////////////////////////////////////////////////////////////////////////////
// CSampleApp:
//

class CSampleApp : public CWinApp
{
public:
    CSampleApp();

// Overrides
    virtual BOOL InitInstance();

    DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////
