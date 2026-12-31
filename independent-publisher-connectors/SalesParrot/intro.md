# SalesParrot Connector

## Overview

SalesParrot is an AI-powered sales engagement and outreach automation platform designed to help businesses identify prospects, enrich lead data, automate personalised outreach across LinkedIn and email, and manage prospect interactions through a unified platform.

The proposed connector enables Power Automate, Power Apps and Microsoft Copilot Studio users to integrate SalesParrot into their business applications and automated workflows. It allows users to manage leads, enrich prospect information, enrol leads in outreach campaigns, monitor conversations and retrieve campaign performance metrics.

---

## What Problem Does This Connector Solve?

Sales and marketing teams often rely on multiple disconnected applications to manage prospecting, customer relationships and sales engagement. 

This creates several operational challenges:
- Manual transfer of lead data between CRM and sales engagement platforms.
- Inconsistent and incomplete prospect information across business systems.
- Repetitive tasks associated with lead segmentation and campaign enrolment.
- Delayed follow-ups and missed sales opportunities.
- Limited visibility into outreach activities and campaign performance.
- Additional development and maintenance costs associated with custom API integrations.

The SalesParrot connector addresses these challenges by providing a low-code integration between SalesParrot and the Microsoft Power Platform ecosystem, enabling organisations to automate sales engagement workflows, maintain consistent lead data and improve sales productivity.

---

## Key Capabilities

- Computes deterministic decisions from business data
- Creates, retrieves, updates and deletes sales leads.
- Supports bulk lead creation and automated lead enrichment.
- Manages lead tags, statuses and segmentation.
- Creates and retrieves lead lists.
- Retrieves outreach campaigns and campaign details.
- Enrols leads into existing outreach campaigns.
- Pauses and stops outreach campaigns.
- Retrieves prospect conversations and marks them as read.
- Retrieves workspace activity and available capabilities.
- Provides access to workspace and campaign performance analytics.
- Supports integration with Dynamics 365, Microsoft Dataverse and other business applications through Power Platform workflows.

---

## Typical Use Cases

- Automated lead capture and management
- Lead enrichment and segmentation
- CRM and Dataverse lead synchronisation
- Automated sales outreach campaign enrolment
- Lead qualification and sales pipeline management
- Prospect engagement and conversation monitoring
- Automated sales follow-up and notifications
- Campaign performance tracking and reporting
- Multichannel sales outreach orchestration
- AI-powered sales assistant integration with Copilot Studio

---

## Prerequisites

To use this connector, you must have:

- An active SalesParrot account.
- A valid SalesParrot API key.
- Appropriate API permissions for the requested operations.

Certain operations may require a paid SalesParrot subscription
or additional workspace permissions.

---

## API Documentation

For detailed information about available endpoints, request
parameters, response schemas and API limitations, refer to the
official [SalesParrot API Documentation](https://salesparrot.com/docs/api).

---

## Authentication

## Authentication

This connector uses API key authentication. The API key is
transmitted through the `Authorization` HTTP header using
the Bearer authentication scheme.

API keys can be generated from the SalesParrot dashboard
under **Settings > Integrations > API Keys**.

Each API request includes the following HTTP header:

```http
Authorization: Bearer <your-api-key>
```

---

## Publisher Contact

For any questions about this connector, please contact:

**Osazee Odigie**  
Email: info@osazeeodigie.com