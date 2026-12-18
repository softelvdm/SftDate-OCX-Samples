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
    ISftDatePtr     m_Appointment;
    ISftDatePtr     m_DueDate;
    ISftCalendarPtr m_Calendar;
    CListCtrl       m_Events;

protected:
    HICON m_hIcon;
    CString m_lastEvent;                // the last event logged, so repeated events are collapsed
    BOOL m_fLastEventDup;

    void AddEvent(const CString& title, const CString& data);
    void LogEvent(UINT id, LPCTSTR lpszEvent, const CString& data = CString(), const CString& value = CString());
    void Layout();
    void ApplyListColors();

    virtual void DoDataExchange(CDataExchange* pDX);
    virtual BOOL OnInitDialog();
    virtual void OnOK();
    virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);

    afx_msg void OnClear();
    afx_msg BOOL OnValueChanged(UINT id);
    afx_msg BOOL OnRangeChanged(UINT id);
    afx_msg BOOL OnValueValidating(UINT id, VARIANT* pNewValue, VARIANT* pNewRangeEnd, VARIANT_BOOL* pCancel);
    afx_msg BOOL OnTextParsing(UINT id, LPCOLESTR lpszText, const VARIANT& current, VARIANT_BOOL* pHandled, VARIANT* pValue);
    afx_msg BOOL OnDropDownOpening(UINT id, VARIANT_BOOL* pCancel);
    afx_msg BOOL OnDropDownOpened(UINT id);
    afx_msg BOOL OnDropDownClosed(UINT id);
    afx_msg BOOL OnDateActivated(UINT id, DATE date);
    afx_msg BOOL OnViewChanged(UINT id);
    afx_msg BOOL OnDisplayChanged(UINT id);
    afx_msg BOOL OnTodayClicked(UINT id);
    afx_msg BOOL OnClearClicked(UINT id);
    afx_msg BOOL OnDarkModeChange(UINT id, VARIANT_BOOL active);
    afx_msg BOOL OnHighContrastChange(UINT id, VARIANT_BOOL active);
    afx_msg BOOL OnDPIChanged(UINT id, long dpi);
    afx_msg BOOL OnKeyDown(UINT id, short* pKeyCode, short shift);
    afx_msg BOOL OnKeyPress(UINT id, short* pKeyAscii);
    afx_msg BOOL OnKeyUp(UINT id, short* pKeyCode, short shift);
    afx_msg BOOL OnMouseDown(UINT id, short button, short shift, long x, long y);
    afx_msg BOOL OnMouseUp(UINT id, short button, short shift, long x, long y);
    afx_msg BOOL OnMouseDblClk(UINT id, short button, short shift, long x, long y);
    afx_msg BOOL OnFocusIn(UINT id);
    afx_msg BOOL OnFocusOut(UINT id);
    DECLARE_MESSAGE_MAP()
    DECLARE_EVENTSINK_MAP()
};

/////////////////////////////////////////////////////////////////////////////
