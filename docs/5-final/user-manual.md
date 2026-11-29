<!--
HANDOFF
Status: Final user guide draft for T4.4
Owner: P2 (Database & Documentation)
Scope: Brand Owner, Factory Owner, Supplier, and Platform Admin workflows
Dependencies: ASP.NET Core Identity; Organization, Verification, Manufacturing Request, Material Listing, and Material Order services
Testing: Review role and status steps against README.md, docs/3-design/schema-description.md, docs/3-design/erd.md, and implemented screens before release
-->

# SILA (صِلة) — End-User Manual

## 1. Purpose and conventions

SILA connects Egyptian clothing brands, garment factories, and raw material suppliers. Sign in using the account associated with your organization. The site shows actions permitted for your role. Dates in records are system timestamps; prices are in Egyptian Pounds (EGP).

There are two separate business workflows:

1. **Manufacturing Request** — a Brand Owner sends production specifications to one Factory Owner and negotiates a unit price.
2. **Material Order** — a Brand Owner or Factory Owner orders catalog items from one Supplier. The Supplier confirms or rejects the order; stock is deducted atomically on confirmation.

An organization must be verified before participating in protected marketplace actions. Keep your contact details and verification documents current. If a page or action is unavailable to your account, contact the Platform Admin.

## 2. Create an account and sign in

### Register as a Brand Owner, Factory Owner, or Supplier

1. Open the SILA home page and choose **Sign up** / **Register**.
2. Select the account type that matches your business: Brand, Factory, or Supplier. An account is assigned one role and creates one organization profile.
3. Enter the requested user and organization details. Use a working email address because account confirmation is sent by email.
4. Choose a strong password and submit the registration form.
5. Open the confirmation email and follow its confirmation link. Check junk mail if it does not arrive.
6. Sign in with the confirmed email and password. Complete or correct your organization profile if prompted.
7. Submit the requested legal verification documents (see §3). The organization remains unverified until the Platform Admin reviews it.

Admin accounts are provisioned internally; public Admin registration is disabled.

### Sign in

1. Choose **Log in** and enter your confirmed email and password.
2. Submit the form. SILA routes you to the role-appropriate area.
3. Use **Log out** when finished on a shared device.

## 3. Organization profile and legal verification

1. Open **Profile** or the organization profile area from the navigation.
2. Review the organization name, city, contact phone, and description. Brand profiles may include a portfolio or Instagram URL; Factory profiles may include an address.
3. Correct incomplete or outdated details and save.
4. Open the verification area and upload the requested proof, such as a **Tax Card** and **Commercial Register**. Select the matching document type for each file.
5. Submit the documents for review. The verification state changes to **Pending Review**.
6. Check the profile for the Admin decision. If rejected, read the review note, replace or correct the document, and submit again.
7. Once **Verified**, use the relevant workflow below.

Only upload documents belonging to your organization. Do not share your password or verification files through public messages.

## 4. Brand Owner guide

### Browse factories and suppliers

1. Sign in as a verified Brand Owner.
2. Choose **Browse Factories** to see eligible verified factory profiles. Review their location, capabilities, description, and contact/profile information.
3. Choose **Browse Suppliers** or the materials catalog to discover verified suppliers and active listings.
4. Search by keyword and use category filters or pagination where available.
5. Open a profile or listing to review specifications, unit, price in EGP, and available quantity. Contact/profile details help you select a suitable counterparty.

### Submit a Manufacturing Request

1. Open the selected Factory profile and choose the action to create a **Manufacturing Request**.
2. Enter the product type, design or technical-pack specification, material requirements, production quantity, and proposed unit price (EGP).
3. Add useful notes, target timing, and a tech-pack attachment if the form offers those fields. Ensure uploaded content is relevant and readable.
4. Review the selected factory and all values; the request is sent to that factory only.
5. Submit. The request appears in your sent requests with its current status and offer history.
6. Open the request details to follow factory decisions and negotiation rounds.

### Negotiate counter-offers

1. When the Factory Owner counter-offers, open the Manufacturing Request details and review the revised unit price and note.
2. Choose the available response: accept the current offer, reject/close the request, or revise your offer with a new unit price and note.
3. Submit once. Each offer/revision is recorded as a negotiation round; check the timeline for the latest position.
4. Continue until both parties accept or the request is rejected/cancelled. Accepted Manufacturing Requests do not reserve or deduct material stock.

### Purchase fabrics and other materials

1. Browse active Material Listings and compare supplier, description, unit, price, and available quantity.
2. Add one or more quantities from the **same Supplier** to a single Material Order. A single order cannot combine suppliers; create separate orders when buying from different suppliers.
3. Review quantities and the total. The submitted order records the listing name, unit, and price as snapshots for the order history.
4. Submit the Material Order. Its status is **Pending Review** until the Supplier acts.
5. Follow the order status from your orders/history area. The Supplier may confirm or reject it. Stock is not deducted when you submit it; deduction occurs atomically when the Supplier confirms.
6. After confirmation, coordinate receipt with the Supplier and follow **Dispatched** and **Delivered** status updates.

## 5. Factory Owner guide

### Review incoming Manufacturing Requests

1. Sign in as a verified Factory Owner and open **Received Requests** (or the received tab in the requests area).
2. Open each pending Manufacturing Request and inspect the design specification, material description, quantity, proposed unit price, notes, and attachment.
3. Decide whether the specification and commercial terms are feasible before responding.

### Accept, reject, or counter-offer

1. For acceptable terms, choose **Accept** and confirm the current offer. Add a decision note if requested.
2. To propose a different price, choose **Counter-Offer**, enter the revised unit price in EGP, and provide a concise note explaining assumptions or scope.
3. To decline, choose **Reject** and give a clear reason where the form permits.
4. Submit the decision. The Brand Owner receives an in-app notification where enabled, and the status/offer timeline records the change.
5. Review any Brand Owner revision from the request details and respond to the current round. Do not treat a counter-offer as accepted until the workflow status says **Accepted**.

### Order raw materials

1. Browse the Material Listings catalog as a buyer and select items from one Supplier for each Material Order.
2. Enter the required quantity and review unit, price, and total before submitting.
3. Track the Material Order as **Pending Review**. The Supplier controls confirmation and stock deduction.
4. After confirmation, monitor dispatch and delivery updates and retain the order record for reference.

## 6. Supplier guide

### Publish a Material Listing

1. Sign in as a verified Supplier and open **My Listings** / supplier catalog management.
2. Choose **Add Listing**.
3. Enter a clear material name, category, description/specification, unit (for example meter, kg, or yard), unit price in EGP, and available quantity.
4. Check spelling, units, and stock carefully, then save. Active listings can be discovered by buyers.
5. To change catalog details or stock, edit the listing and save. To stop new purchases without erasing history, deactivate the listing; referenced listings are retained for historical orders.
6. A zero-quantity listing is shown as out of stock and cannot satisfy a positive requested quantity.

### Review and atomically confirm a buyer's Material Order

1. Open **Incoming Material Orders** and select a **Pending Review** order.
2. Confirm that the order is addressed to your organization. Review each line, requested quantity, unit, snapshot price, and total.
3. Check that you can fulfil all lines. Choose **Confirm** to accept or **Reject** and provide a rejection reason if you cannot fulfil it.
4. On confirmation, SILA checks and deducts all required stock in one database transaction. If any line lacks sufficient stock or a concurrent confirmation has consumed it, the transaction fails as a whole; no partial deduction is committed. Refresh the order and listing stock, then contact the buyer or reject as appropriate.
5. A successful confirmation changes the order to **Confirmed** and records stock movements for audit. Do not manually subtract the order quantity a second time.

### Update dispatch and delivery

1. For a **Confirmed** order, prepare the items and shipment.
2. Open the order and choose **Mark Dispatched** when it has actually left your custody. Add tracking or dispatch details if available.
3. When delivery is completed, open the order and choose **Mark Delivered**.
4. Verify the displayed status after each update. The lifecycle is **Confirmed → Dispatched → Delivered**; keep dispatch and delivery updates factual.

## 7. Platform Admin guide

Admin accounts are seeded/managed internally and do not use public registration.

1. Sign in using the provisioned Admin account.
2. Open the organization verification review queue and select a **Pending Review** organization.
3. Check the organization identity and submitted **Tax Card** and **Commercial Register** files. Ensure the documents correspond to the business profile and are legible.
4. Choose **Approve** when requirements are satisfied. The organization becomes **Verified** and can access protected marketplace actions.
5. Choose **Reject** when documents are missing, invalid, or inconsistent. Enter a specific, actionable review note so the organization knows what to correct.
6. Confirm the decision and verify the resulting status. The organization can upload corrected documents and resubmit for a new review.

Review only the organization selected in the queue. Verification decisions do not make the Admin the owner of the business or its orders.

## 8. Status and record history

- **Manufacturing Request:** `PendingApproval`, `CounterOffered`, `Accepted`, `Rejected`, or `Cancelled`.
- **Material Order:** `PendingReview`, `Confirmed`, `Rejected`, `Dispatched`, `Delivered`, or `Cancelled`.
- **Organization verification:** `Unverified`, `PendingReview`, `Verified`, or `Rejected`.

Status history is an audit trail. Review it when resolving a disagreement; do not assume a proposal is binding until the workflow shows the resulting status. Material Order line snapshots preserve the price, name, and unit used when the order was placed.

## 9. Help and common issues

- **Cannot access marketplace action:** confirm your email and organization verification status; ask the Admin to review a pending/rejected verification.
- **Factory or Supplier not listed:** directories show verified organizations and active listings; check spelling/filter settings or ask the organization to complete verification.
- **Order cannot be confirmed:** available stock may have changed or be insufficient. Refresh stock and review the order before responding; failed atomic confirmation does not partially reserve stock.
- **Wrong listing information:** update/deactivate your own listing. Existing Material Orders retain their snapshots.
- **Wrong negotiation terms:** review the latest Request Offer and current status before submitting another response.
- **Account access or technical issue:** use the project support channel and include the relevant record identifier, not passwords or sensitive document contents.
