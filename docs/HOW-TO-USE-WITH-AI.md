# 🤖 How to Use This Documentation with AI

## 📖 Purpose

This documentation is specifically designed to be used with AI assistants (like Claude, ChatGPT, etc.) during project development. The documents provide detailed context so the AI can help you effectively.

---

## 🎯 Usage Strategies

### 1. **Starting a Session**

At the beginning of each development session with the AI, provide general context:

**Example:**
```
"Hi, I'm working on the SimpleMarketPlace project. 
Please read docs/README.md and docs/01-project-overview.md 
to understand the project."
```

The AI will read these documents and have complete context about:
- What the project is
- Technology stack
- General structure

---

### 2. **Developing Specific Features**

When implementing a feature, mention the relevant document:

**Example for Authentication:**
```
"I'm going to implement the authentication system. 
Read docs/07-authentication.md and docs/02-backend-architecture.md 
and help me create the AuthService."
```

**Example for Messaging:**
```
"I need to implement real-time chat. 
Review docs/06-websockets.md and guide me through the ChatHub implementation."
```

---

### 3. **Architecture Review**

If you have questions about code structure:

**Example:**
```
"Where should I place the bid validation logic? 
Check docs/02-backend-architecture.md to answer."
```

---

### 4. **Convention Verification**

To ensure your code follows standards:

**Example:**
```
"Review this code and verify it complies with conventions 
in docs/08-conventions.md:

[your code here]
"
```

---

### 5. **Step-by-Step Implementation**

When starting a new phase:

**Example:**
```
"I'm starting Phase 2 (Listings CRUD). 
Read docs/09-development-guide.md section 'Phase 2' 
and guide me step by step through the implementation."
```

---

### 6. **Problem Solving**

If you encounter an error:

**Example:**
```
"I have an error in the SignalR connection. 
Check docs/06-websockets.md section 'Troubleshooting' 
and help me fix it."
```

---

### 7. **Creating Endpoints**

When creating new API endpoints:

**Example:**
```
"I need to create an endpoint to filter listings by category. 
Check docs/05-api-endpoints.md and docs/02-backend-architecture.md 
to maintain consistency with existing endpoints."
```

---

## 🔍 Document Map by Task

### For Authentication and Users
- `07-authentication.md` - Complete JWT system
- `02-backend-architecture.md` - Where to place code
- `03-frontend-architecture.md` - How to implement in Angular
- `08-conventions.md` - Code standards

### For Entity CRUD (Listings, Auctions, etc.)
- `02-backend-architecture.md` - Repository and Service pattern
- `04-data-model.md` - Models and relationships
- `05-api-endpoints.md` - Endpoint structure
- `08-conventions.md` - Naming and structure

### For Real-Time Messaging
- `06-websockets.md` - Complete SignalR
- `04-data-model.md` - Message models
- `05-api-endpoints.md` - Complementary REST endpoints

### For Frontend
- `03-frontend-architecture.md` - Structure and components
- `08-conventions.md` - TypeScript/Angular standards
- Specific backend document to understand the API

### For Deployment
- `10-deployment.md` - Complete deployment guide
- `07-authentication.md` - Security environment variables

---

## 💡 Tips for Better Results

### ✅ Best Practices

1. **Be specific when mentioning documents**
   ```
   ✅ "Read docs/02-backend-architecture.md section 'Repository Pattern'"
   ❌ "Read the documentation"
   ```

2. **Provide phase context**
   ```
   ✅ "I'm in Phase 2, implementing the listings service"
   ❌ "Help me with the code"
   ```

3. **Mention conventions when requesting code**
   ```
   ✅ "Create the UserRepository following conventions in docs/08-conventions.md"
   ❌ "Create the UserRepository"
   ```

4. **Reference multiple documents when necessary**
   ```
   ✅ "Read docs/04-data-model.md for the model and docs/05-api-endpoints.md 
       for DTOs, then create the controller"
   ❌ "Create the controller"
   ```

### ❌ Avoid

1. **Vague requests without context**
   ```
   ❌ "Help me with my project"
   ```

2. **Not mentioning relevant documentation**
   ```
   ❌ "How do I do login?" 
   ✅ "According to docs/07-authentication.md, how do I implement login?"
   ```

3. **Requesting code without specifying conventions**
   ```
   ❌ "Give me the service code"
   ✅ "Create the service following the structure in docs/02-backend-architecture.md"
   ```

---

## 📝 Prompt Templates

### Implementing a New Feature

```
I want to implement [FEATURE].

Please:
1. Read docs/[RELEVANT-DOCUMENT].md
2. Verify the structure in docs/02-backend-architecture.md (or 03 for frontend)
3. Review the data model in docs/04-data-model.md
4. Make sure to follow conventions in docs/08-conventions.md

Then guide me step by step through the implementation.
```

### Reviewing Existing Code

```
Review this code:

[YOUR CODE]

Please:
1. Verify it follows conventions in docs/08-conventions.md
2. Confirm it's in the correct location according to docs/02-backend-architecture.md
3. Suggest improvements following project principles

```

### Fixing a Bug

```
I have this error: [ERROR DESCRIPTION]

[RELEVANT CODE]

Please:
1. Check the Troubleshooting section in the relevant document
2. Identify the problem
3. Propose a solution that follows our conventions

Possibly relevant documents:
- docs/06-websockets.md (if SignalR)
- docs/07-authentication.md (if JWT)
- docs/[OTHER].md
```

### Continuing Development

```
I'm in Phase [X] of docs/09-development-guide.md, 
specifically at step [Y].

I've completed:
- [x] Step 1
- [x] Step 2
- [ ] Step 3 (currently here)

Help me complete the current step.
```

---

## 🔄 Recommended Workflow

### Typical Development Session

1. **Start**
   ```
   "Hi, let's continue with the SimpleMarketPlace project. 
   I'm in Phase [X]. Can you read docs/09-development-guide.md 
   to see where we are?"
   ```

2. **Planning**
   ```
   "According to the guide, today I need to implement [FEATURE]. 
   Which documents should I consider?"
   ```
   
   The AI will tell you which documents to read.

3. **Implementation**
   ```
   "Read [SUGGESTED DOCUMENTS] and help me implement [FEATURE]"
   ```

4. **Review**
   ```
   "Review the code we just created against docs/08-conventions.md"
   ```

5. **Testing**
   ```
   "Help me test this. What test cases should I cover 
   according to the documentation?"
   ```

6. **Closing**
   ```
   "Update the docs/09-development-guide.md file to mark 
   this step as completed"
   ```

---

## 📚 Documentation Updates

### When to Update

Ask the AI to update documentation when:

1. **You add a new undocumented feature**
   ```
   "We just implemented [FEATURE]. 
   Update docs/05-api-endpoints.md with the new endpoints."
   ```

2. **You change the architecture**
   ```
   "We moved services to a new structure. 
   Update docs/02-backend-architecture.md to reflect this."
   ```

3. **You make important technical decisions**
   ```
   "We decided to use [TECHNOLOGY] instead of [OTHER]. 
   Update docs/01-project-overview.md with this decision."
   ```

---

## 🎯 Real Usage Examples

### Example 1: Implementing Login

```
User:
"Hi, I'm going to implement the login system. 
Read docs/07-authentication.md and docs/02-backend-architecture.md.
Then help me create:
1. The LoginRequestDto
2. The AuthService with Login method
3. The endpoint in AuthController

Following conventions in docs/08-conventions.md"

AI:
[Reads documents]
[Provides step-by-step implementation based on docs]
```

### Example 2: Debugging WebSocket

```
User:
"My SignalR connection fails with 401 error. 
Check docs/06-websockets.md 'Security' section 
and docs/07-authentication.md to help me fix it.

This is my code:
[code]"

AI:
[Analyzes based on docs]
[Identifies authentication problem]
[Proposes solution according to documentation]
```

### Example 3: Adding New Feature

```
User:
"I want to add a favorites system for users 
to save listings. 

Read:
- docs/04-data-model.md (to see how to add the table)
- docs/02-backend-architecture.md (to structure the code)
- docs/05-api-endpoints.md (to maintain API consistency)

Then guide me through:
1. Model design
2. Migration
3. Repository
4. Service
5. Controller"

AI:
[Reads all mentioned documents]
[Proposes implementation consistent with project]
```

---

## ✅ Effective Usage Checklist

Before each AI question:

- [ ] Did I mention the relevant document?
- [ ] Did I give context about which phase/step I'm on?
- [ ] Did I ask to follow conventions?
- [ ] Was I specific about what I need?
- [ ] Does the AI have enough information to help me?

---

## 🚀 Conclusion

This documentation is your **map** and the AI is your **navigator**. 

- Documentation defines **what** and **how** to build
- AI helps you **implement it** following those guidelines

The more specific you are when referencing documents, 
the better and more consistent the results will be.

**Happy coding! 🎉**
