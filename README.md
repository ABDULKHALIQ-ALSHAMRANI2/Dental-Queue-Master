<div align="center">
  <h1>🦷 DentalQueueMaster ⚙️</h1>
  <p><strong>A Polished C# Console Application for Smart Clinic Queue Management</strong></p>
  <p>🛡️ Powered by the FIFO Data Structure Architecture 🛡️</p>
</div>

<hr />

<h2>🎯 Overview</h2>
<p>
  <strong>DentalQueueMaster</strong> is an interactive management tool designed to organize patient flows inside a dental clinic efficiently. By utilizing the <code>Queue&lt;T&gt;</code> data structure, it ensures absolute fairness: the first patient to arrive at the reception is the first one called into the clinic room.
</p>

<hr />

<h2>💎 Key Features</h2>
<ul>
  <li><strong>Patient Registration (Enqueue):</strong> Seamlessly appends new patients to the tail end of the waiting line.</li>
  <li><strong>Doctor Call System (Dequeue):</strong> Safely retrieves and removes the front-most patient when the doctor is ready.</li>
  <li><strong>Live Analytics (Peek & Show):</strong> Allows staff to snapshot the entire waiting room or peek at who's next in line without disrupting the queue flow.</li>
  <li><strong>Robust UX Protections:</strong> Built-in input sanitization routines and custom error boundaries to keep the system crash-proof.</li>
</ul>

<hr />

<h2> The Core Logic (FIFO Principle)</h2>
<p>The application implements the strict <strong>First-In, First-Out (FIFO)</strong> memory management logic:</p>
<blockquote>
  <p><em>"Patients leave the queue in the exact sequence they entered it, mirroring a real-world waiting line perfectly."</em></p>
</blockquote>

<hr />

<h2> Installation & Execution</h2>
<ol>
  <li>Clone the repository using your terminal:</li>
  <pre><code>git clone https://github.com/YOUR_USERNAME/DentalQueueMaster.git</code></pre>
  <li>Launch <strong>Visual Studio</strong> and open the <code>.sln</code> solution file.</li>
  <li>Press <kbd>Ctrl</kbd> + <kbd>F5</kbd> to compile and execute the interface.</li>
</ol>

<hr />

<div align="center">
  <h3>🧑‍💻 Developed with Passion by <strong>C#Fazza++</strong> </h3>
</div>
