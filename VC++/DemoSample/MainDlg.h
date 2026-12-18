/****************************************************************************/
/* SftDate/OCX 2.0 - ActiveX Date and Calendar Controls                     */
/* Copyright (C) 2026  Softel vdm, Inc. All Rights Reserved.                */
/****************************************************************************/

#include "resource.h"

/////////////////////////////////////////////////////////////////////////////
// CMainDlg dialog

class CMainDlg : public CDialog
{
public:
    CMainDlg(CWnd* pParent = NULL);

    enum { IDD = IDD_MAIN };
    enum { FIELDS = 10 };
    ISftDatePtr     m_Fields[FIELDS];
    ISftCalendarPtr m_Calendar;

protected:
    HICON m_hIcon;
    DATE m_minDate, m_maxDate;          // the controls' own limits

    // calls f for each field and the calendar; both have the same common properties and Calendar object
    template <class F> void ForEachControl(F f) {
        for (int i = 0; i < FIELDS; ++i)
            f(m_Fields[i]);
        f(m_Calendar);
    }
    int CurSel(int id);
    void InitControls();
    void Layout();
    void ShowSelection();
    CString FormatLongDate(DATE date);
    void SetHolidays(BOOL fShow);
    void SetColorScheme(UINT id, BOOL fOn);

    virtual BOOL OnInitDialog();
    virtual void OnOK();
    virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);

    afx_msg void OnOption(UINT id);
    afx_msg BOOL OnDayFormatting(UINT id, LPDISPATCH pDay);
    afx_msg BOOL OnDarkModeChange(UINT id, VARIANT_BOOL active);
    afx_msg BOOL OnCalendarChanged();
    DECLARE_MESSAGE_MAP()
    DECLARE_EVENTSINK_MAP()
};

/////////////////////////////////////////////////////////////////////////////
